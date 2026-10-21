using System.Collections;
using UnityEngine;

public enum LepeshkaMarkerType
{
    Checkpoint,
    Finish,
    Hint,
    Landing
}

[RequireComponent(typeof(BoxCollider))]
public sealed class LepeshkaLevelMarker : MonoBehaviour
{
    [SerializeField] private LepeshkaMarkerType markerType;
    [SerializeField, TextArea(2, 4)] private string hintMessage;

    private bool activated;
    private Transform stampVisual;

    private void Awake()
    {
        BoxCollider trigger = GetComponent<BoxCollider>();
        trigger.isTrigger = true;
        if (markerType == LepeshkaMarkerType.Checkpoint || markerType == LepeshkaMarkerType.Finish)
        {
            CreateVisualStamp();
        }
    }

    public void Configure(LepeshkaMarkerType type, string message)
    {
        markerType = type;
        hintMessage = message;
        bool needsStamp = type == LepeshkaMarkerType.Checkpoint || type == LepeshkaMarkerType.Finish;
        if (needsStamp && stampVisual == null)
        {
            CreateVisualStamp();
        }
        else if (!needsStamp && stampVisual != null)
        {
            Destroy(stampVisual.gameObject);
            stampVisual = null;
        }
    }

    private void OnTriggerEnter(Collider other) => TryActivate(other);
    private void OnTriggerStay(Collider other) => TryActivate(other);

    private void TryActivate(Collider other)
    {
        if (activated)
        {
            return;
        }

        Rigidbody otherBody = other.attachedRigidbody;
        LepeshkaLevelFlow flow = otherBody != null
            ? otherBody.GetComponent<LepeshkaLevelFlow>()
            : other.GetComponentInParent<LepeshkaLevelFlow>();
        if (flow == null)
        {
            return;
        }

        ThirdPersonController controller = flow.GetComponent<ThirdPersonController>();
        if (markerType == LepeshkaMarkerType.Hint)
        {
            activated = true;
            flow.ShowStatusMessage(hintMessage, 4.5f);
            return;
        }

        if (controller != null && !controller.IsGrounded)
        {
            return;
        }

        if (markerType == LepeshkaMarkerType.Landing)
        {
            activated = true;
            flow.ShowStatusMessage(hintMessage, 3.2f);
            LepeshkaProceduralAudio.PlayTone(flow.GetComponent<AudioSource>(), 740f, 0.13f, 0.3f);
            return;
        }

        if (markerType == LepeshkaMarkerType.Checkpoint)
        {
            activated = flow.SetCheckpoint(transform);
            if (activated)
            {
                StartCoroutine(PulseStamp());
            }
            return;
        }

        activated = true;
        flow.CompleteLevel();
        StartCoroutine(PulseStamp());
    }

    private void CreateVisualStamp()
    {
        GameObject stamp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        stamp.name = markerType == LepeshkaMarkerType.Checkpoint
            ? "Зелёная печать контрольной точки"
            : "Золотая печать финиша";
        stamp.transform.SetParent(transform, false);
        stamp.transform.localPosition = new Vector3(0f, -0.27f, 0f);
        stamp.transform.localScale = markerType == LepeshkaMarkerType.Checkpoint
            ? new Vector3(1.45f, 0.045f, 1.45f)
            : new Vector3(0.72f, 0.045f, 0.72f);

        Collider stampCollider = stamp.GetComponent<Collider>();
        if (stampCollider != null)
        {
            Destroy(stampCollider);
        }

        Renderer stampRenderer = stamp.GetComponent<Renderer>();
        stampRenderer.material.color = markerType == LepeshkaMarkerType.Checkpoint
            ? new Color(0.2f, 0.9f, 0.38f)
            : new Color(1f, 0.68f, 0.08f);
        stampRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        stampRenderer.receiveShadows = false;
        stampVisual = stamp.transform;
    }

    private IEnumerator PulseStamp()
    {
        if (stampVisual == null)
        {
            yield break;
        }

        Vector3 startScale = stampVisual.localScale;
        Vector3 peakScale = startScale * 1.22f;
        float elapsed = 0f;
        const float duration = 0.24f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float pulse = Mathf.Sin(Mathf.Clamp01(elapsed / duration) * Mathf.PI);
            stampVisual.localScale = Vector3.Lerp(startScale, peakScale, pulse);
            yield return null;
        }
        stampVisual.localScale = startScale;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = markerType switch
        {
            LepeshkaMarkerType.Checkpoint => new Color(0.2f, 0.9f, 0.38f),
            LepeshkaMarkerType.Finish => new Color(1f, 0.68f, 0.08f),
            LepeshkaMarkerType.Landing => Color.green,
            _ => Color.cyan
        };
        Gizmos.DrawWireSphere(transform.position, 0.35f);
    }
}
