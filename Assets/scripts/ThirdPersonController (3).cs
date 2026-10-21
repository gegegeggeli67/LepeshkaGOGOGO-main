using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody))]
public class ThirdPersonController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 24f;
    [SerializeField] private float deceleration = 30f;
    [SerializeField, Range(0f, 1f)] private float airControl = 0.75f;
    [SerializeField] private float turnSpeed = 720f;

    [Header("Camera")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float cameraDistance = 5f;
    [SerializeField] private float cameraHeight = 2f;
    [SerializeField] private Transform cameraTransform;

    [Header("Visual Rolling")]
    [Tooltip("Assign the mesh-only child here. Keep the Rigidbody and colliders on the player root.")]
    [SerializeField] private Transform visualRoot;
    [SerializeField, Min(0.05f)] private float rollingRadius = 0.5f;

    [Header("Jump Settings")]
    [SerializeField, Min(0f)] private float shortJumpSpeed = 5f;
    [SerializeField, Min(0f)] private float highJumpSpeed = 9f;
    [SerializeField, Range(0.1f, 0.5f)] private float doubleTapTime = 0.22f;
    [SerializeField, Range(0.05f, 0.4f)] private float coyoteTime = 0.15f;
    [SerializeField, Range(0.05f, 0.4f)] private float jumpBufferTime = 0.15f;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayers = ~0;
    [SerializeField, Min(0.03f)] private float groundCheckRadius = 0.18f;
    [SerializeField, Min(0f)] private float groundCheckDistance = 0.12f;

    [Header("Obstacle")]
    [SerializeField] private string obstacleTag = "Obstacle";

    private Rigidbody rb;
    private Collider bodyCollider;
    private Quaternion visualStartLocalRotation = Quaternion.identity;

    private float cameraYaw;
    private float cameraPitch = 15f;
    private Vector3 moveDirection;
    private Vector3 externalAcceleration;
    private Vector3 windVelocity;

    private bool isGrounded;
    private bool jumpUsed;
    private float coyoteTimer;

    private bool waitingForSecondTap;
    private float firstTapTime;
    private bool hasBufferedJump;
    private float jumpBufferTimer;
    private JumpType bufferedJumpType;
    private bool bufferedJumpHadGroundGrace;

    private enum JumpType
    {
        None,
        Short,
        High
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        bodyCollider = FindBodyCollider();

        if (visualRoot != null)
        {
            visualStartLocalRotation = visualRoot.localRotation;
        }

        if (bodyCollider == null)
        {
            Debug.LogError(
                "ThirdPersonController needs a non-trigger Collider on the player or one of its children.",
                this
            );
            enabled = false;
            return;
        }

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        // Keep the physics body upright. The visual child supplies the rolling animation.
        rb.constraints |= RigidbodyConstraints.FreezeRotationX |
                          RigidbodyConstraints.FreezeRotationZ;
    }

    private void Start()
    {
        isGrounded = CheckGrounded();
        if (isGrounded)
        {
            coyoteTimer = coyoteTime;
        }
    }

    private void Update()
    {
        ReadMovementInput();
        ReadCameraInput();

        if (waitingForSecondTap && Time.time - firstTapTime > doubleTapTime)
        {
            waitingForSecondTap = false;
        }

        if (hasBufferedJump)
        {
            jumpBufferTimer -= Time.deltaTime;
            if (jumpBufferTimer <= 0f)
            {
                ClearBufferedJump();
            }
        }

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            HandleJumpInput();
        }
    }

    private void ReadMovementInput()
    {
        Vector2 moveInput = Vector2.zero;

        if (Keyboard.current != null)
        {
            moveInput.x = (Keyboard.current.dKey.isPressed ? 1f : 0f) -
                          (Keyboard.current.aKey.isPressed ? 1f : 0f);
            moveInput.y = (Keyboard.current.wKey.isPressed ? 1f : 0f) -
                          (Keyboard.current.sKey.isPressed ? 1f : 0f);
        }

        Vector3 forward = Quaternion.Euler(0f, cameraYaw, 0f) * Vector3.forward;
        Vector3 right = Quaternion.Euler(0f, cameraYaw, 0f) * Vector3.right;
        moveDirection = (forward * moveInput.y + right * moveInput.x).normalized;
    }

    private void ReadCameraInput()
    {
        if (Mouse.current == null)
        {
            return;
        }

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        cameraYaw += mouseDelta.x * mouseSensitivity;
        cameraPitch -= mouseDelta.y * mouseSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch, -30f, 70f);
    }

    private void HandleJumpInput()
    {
        // The first press is held briefly so a second press can select the high jump.
        if (waitingForSecondTap && Time.time - firstTapTime <= doubleTapTime)
        {
            waitingForSecondTap = false;
            bufferedJumpType = JumpType.High;
            hasBufferedJump = true;
            jumpBufferTimer = jumpBufferTime;
            bufferedJumpHadGroundGrace |= isGrounded || coyoteTimer > 0f;
            return;
        }

        waitingForSecondTap = true;
        firstTapTime = Time.time;
        bufferedJumpType = JumpType.Short;
        hasBufferedJump = true;
        bufferedJumpHadGroundGrace = isGrounded || coyoteTimer > 0f;

        // Preserve a full landing buffer after the double-tap decision window ends.
        jumpBufferTimer = jumpBufferTime + doubleTapTime;
    }

    private void FixedUpdate()
    {
        isGrounded = CheckGrounded();
        UpdateGroundTimers();
        ApplyGroundedVerticalDamping();
        ApplyMovement();
        ApplyTurning();
        TryConsumeJump();
        ApplyVisualRolling();
    }

    private void UpdateGroundTimers()
    {
        if (isGrounded)
        {
            coyoteTimer = coyoteTime;

            // Re-arm only after landing while descending or at rest.
            if (jumpUsed && rb.linearVelocity.y <= 0.1f)
            {
                jumpUsed = false;
            }
        }
        else
        {
            coyoteTimer = Mathf.Max(0f, coyoteTimer - Time.fixedDeltaTime);
        }
    }

    private void ApplyGroundedVerticalDamping()
    {
        if (!isGrounded || rb.linearVelocity.y >= 0f)
        {
            return;
        }

        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;
        rb.linearVelocity = velocity;
    }

    private void ApplyMovement()
    {
        Vector3 velocity = rb.linearVelocity;
        Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);

        // Model the fan as a small horizontal drift included in the movement target.
        // The player can steer against it, and it fades quickly after leaving the airflow.
        windVelocity += Vector3.ProjectOnPlane(externalAcceleration, Vector3.up) * Time.fixedDeltaTime;
        externalAcceleration = Vector3.zero;
        windVelocity = Vector3.MoveTowards(windVelocity, Vector3.zero, 2.2f * Time.fixedDeltaTime);
        windVelocity = Vector3.ClampMagnitude(windVelocity, 1.8f);

        Vector3 targetVelocity = moveDirection * moveSpeed + windVelocity;
        targetVelocity = Vector3.ClampMagnitude(targetVelocity, moveSpeed + 1.6f);
        float control = isGrounded ? 1f : airControl;
        float rate = moveDirection.sqrMagnitude > 0.001f ? acceleration : deceleration;

        horizontalVelocity = Vector3.MoveTowards(
            horizontalVelocity,
            targetVelocity,
            rate * control * Time.fixedDeltaTime
        );

        rb.linearVelocity = new Vector3(horizontalVelocity.x, velocity.y, horizontalVelocity.z);
    }

    public void AddExternalAcceleration(Vector3 acceleration)
    {
        externalAcceleration = Vector3.ClampMagnitude(
            externalAcceleration + Vector3.ProjectOnPlane(acceleration, Vector3.up),
            8f
        );
    }

    public void LaunchFromSpring(float verticalSpeed)
    {
        if (rb == null || verticalSpeed <= 0f)
        {
            return;
        }

        Vector3 velocity = rb.linearVelocity;
        velocity.y = Mathf.Max(velocity.y, verticalSpeed);
        rb.linearVelocity = velocity;
        jumpUsed = true;
        coyoteTimer = 0f;
        waitingForSecondTap = false;
        ClearBufferedJump();
    }
    private void ApplyTurning()
    {
        if (moveDirection.sqrMagnitude <= 0.001f)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
        Quaternion nextRotation = Quaternion.RotateTowards(
            rb.rotation,
            targetRotation,
            turnSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(nextRotation);
    }

    private void TryConsumeJump()
    {
        if (waitingForSecondTap || !hasBufferedJump || jumpUsed)
        {
            return;
        }

        if (!isGrounded && coyoteTimer <= 0f && !bufferedJumpHadGroundGrace)
        {
            return;
        }

        float jumpSpeed = bufferedJumpType == JumpType.High
            ? highJumpSpeed
            : shortJumpSpeed;

        Vector3 velocity = rb.linearVelocity;
        velocity.y = jumpSpeed;
        rb.linearVelocity = velocity;

        jumpUsed = true;
        coyoteTimer = 0f;
        ClearBufferedJump();
        waitingForSecondTap = false;
    }

    private void ApplyVisualRolling()
    {
        if (visualRoot == null)
        {
            return;
        }

        Vector3 horizontalVelocity = new Vector3(
            rb.linearVelocity.x,
            0f,
            rb.linearVelocity.z
        );

        float speed = horizontalVelocity.magnitude;
        if (speed <= 0.01f)
        {
            return;
        }

        Vector3 direction = horizontalVelocity / speed;
        Vector3 worldRollAxis = Vector3.Cross(Vector3.up, direction).normalized;
        Vector3 localRollAxis = transform.InverseTransformDirection(worldRollAxis);
        float degrees = speed / rollingRadius * Mathf.Rad2Deg * Time.fixedDeltaTime;

        visualRoot.localRotation = Quaternion.AngleAxis(degrees, localRollAxis) *
                                   visualRoot.localRotation;
    }

    private bool CheckGrounded()
    {
        if (bodyCollider == null)
        {
            return false;
        }

        Bounds bounds = bodyCollider.bounds;
        float radius = Mathf.Max(
            0.03f,
            Mathf.Min(groundCheckRadius, bounds.extents.x * 0.9f, bounds.extents.z * 0.9f)
        );

        Vector3 origin = new Vector3(
            bounds.center.x,
            bounds.min.y + radius + groundCheckDistance,
            bounds.center.z
        );

        RaycastHit[] hits = Physics.SphereCastAll(
            origin,
            radius,
            Vector3.down,
            groundCheckDistance + 0.03f,
            groundLayers,
            QueryTriggerInteraction.Ignore
        );

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider == null || hit.collider.attachedRigidbody == rb)
            {
                continue;
            }

            if (hit.collider.transform == transform || hit.collider.transform.IsChildOf(transform))
            {
                continue;
            }

            // Ignore walls and steep faces.
            if (hit.normal.y >= 0.6f)
            {
                return true;
            }
        }

        return false;
    }

    private Collider FindBodyCollider()
    {
        Collider[] colliders = GetComponentsInChildren<Collider>(true);
        foreach (Collider candidate in colliders)
        {
            if (candidate.enabled && !candidate.isTrigger)
            {
                return candidate;
            }
        }

        return null;
    }

    private void ClearBufferedJump()
    {
        hasBufferedJump = false;
        jumpBufferTimer = 0f;
        bufferedJumpType = JumpType.None;
        bufferedJumpHadGroundGrace = false;
    }

    public void SetMouseSensitivity(float value)
    {
        mouseSensitivity = Mathf.Clamp(value, 0.1f, 10f);
    }

    private void LateUpdate()
    {
        if (cameraTransform == null)
        {
            return;
        }

        Quaternion rotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);
        Vector3 targetPosition = transform.position + Vector3.up * cameraHeight;

        cameraTransform.position = targetPosition -
                                   rotation * Vector3.forward * cameraDistance;
        cameraTransform.rotation = rotation;
    }

    public bool IsGrounded => isGrounded;

    public void ResetAfterRespawn(Vector3 position, Quaternion rotation)
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }

        rb.position = position;
        rb.rotation = rotation;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.SetPositionAndRotation(position, rotation);

        if (visualRoot != null)
        {
            visualRoot.localRotation = visualStartLocalRotation;
        }

        moveDirection = Vector3.zero;
        externalAcceleration = Vector3.zero;
        windVelocity = Vector3.zero;
        isGrounded = true;
        jumpUsed = false;
        coyoteTimer = coyoteTime;
        waitingForSecondTap = false;
        ClearBufferedJump();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(obstacleTag))
        {
            LepeshkaLevelFlow levelFlow = GetComponent<LepeshkaLevelFlow>();
            if (levelFlow != null)
            {
                levelFlow.RespawnFromObstacle();
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}


