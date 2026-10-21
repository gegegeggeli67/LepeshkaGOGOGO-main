using UnityEngine;

public sealed class MenuModelAnimator : MonoBehaviour
{
    [SerializeField, Min(0f)] private float degreesPerSecond = 18f;
    [SerializeField, Min(0f)] private float bobHeight = 0.12f;
    [SerializeField, Min(0f)] private float bobFrequency = 1.3f;

    private Vector3 basePosition;
    private Quaternion baseRotation;

    private void Start()
    {
        basePosition = transform.localPosition;
        baseRotation = transform.localRotation;
    }

    private void Update()
    {
        float time = Time.unscaledTime;
        transform.localRotation = baseRotation *
                                  Quaternion.Euler(0f, time * degreesPerSecond, 0f);
        transform.localPosition = basePosition +
                                  Vector3.up * Mathf.Sin(time * bobFrequency) * bobHeight;
    }
}
