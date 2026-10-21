using UnityEngine;

public sealed class MenuAtmosphere : MonoBehaviour
{
    [SerializeField, Min(0f)] private float driftDistance = 0.14f;
    [SerializeField, Min(0f)] private float driftSpeed = 0.8f;
    [SerializeField, Min(0f)] private float spinSpeed = 22f;

    private Transform[] particles;
    private Vector3[] startPositions;
    private float[] phases;

    private void Awake()
    {
        int count = transform.childCount;
        particles = new Transform[count];
        startPositions = new Vector3[count];
        phases = new float[count];

        for (int i = 0; i < count; i++)
        {
            particles[i] = transform.GetChild(i);
            startPositions[i] = particles[i].localPosition;
            phases[i] = i * 1.618f;
        }
    }

    private void Update()
    {
        float time = Time.unscaledTime;
        for (int i = 0; i < particles.Length; i++)
        {
            Transform particle = particles[i];
            if (particle == null)
                continue;

            particle.localPosition = startPositions[i] +
                                     Vector3.up * Mathf.Sin(time * driftSpeed + phases[i]) * driftDistance;
            particle.Rotate(Vector3.up, spinSpeed * Time.unscaledDeltaTime, Space.Self);
        }
    }
}
