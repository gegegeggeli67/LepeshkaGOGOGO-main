using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class JumpPad : MonoBehaviour
{
    [SerializeField, Min(1f)] private float launchSpeed = 8.5f;
    private readonly HashSet<ThirdPersonController> launchedControllers = new HashSet<ThirdPersonController>();

    private void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        ThirdPersonController controller = GetController(other);
        if (controller == null || !launchedControllers.Add(controller))
        {
            return;
        }
        controller.LaunchFromSpring(launchSpeed);
        LepeshkaProceduralAudio.PlayTone(controller.GetComponent<AudioSource>(), 720f, 0.16f, 0.35f);
    }

    private void OnTriggerExit(Collider other)
    {
        ThirdPersonController controller = GetController(other);
        if (controller != null)
        {
            launchedControllers.Remove(controller);
        }
    }

    private static ThirdPersonController GetController(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;
        return body != null
            ? body.GetComponent<ThirdPersonController>()
            : other.GetComponentInParent<ThirdPersonController>();
    }
}
