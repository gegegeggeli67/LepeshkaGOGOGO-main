using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class InspectorFan : MonoBehaviour
{
    [Header("График инспектора")]
    [SerializeField, Min(0.1f)] private float warningDuration = 1.1f;
    [SerializeField, Min(0.1f)] private float activeDuration = 1.8f;
    [SerializeField, Min(0.1f)] private float restDuration = 3.2f;

    [Header("Поток воздуха")]
    [SerializeField] private Vector3 localWindDirection = Vector3.right;
    [SerializeField, Min(0f)] private float windAcceleration = 2.4f;

    private Renderer warningLamp;
    private Transform rotor;
    private bool isBlowing;
    private AudioSource audioSource;

    private void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        CreateVisuals();
    }

    private void Start()
    {
        StartCoroutine(RunInspectionCycle());
    }

    private void Update()
    {
        if (rotor != null && isBlowing)
        {
            rotor.Rotate(Vector3.forward, 720f * Time.deltaTime, Space.Self);
        }
    }

    private IEnumerator RunInspectionCycle()
    {
        while (true)
        {
            isBlowing = false;
            SetLamp(new Color(1f, 0.72f, 0.12f));
            LepeshkaProceduralAudio.PlayTone(audioSource, 620f, 0.12f, 0.35f);
            yield return new WaitForSeconds(warningDuration);

            isBlowing = true;
            SetLamp(new Color(0.96f, 0.18f, 0.12f));
            LepeshkaProceduralAudio.PlayTone(audioSource, 220f, 0.2f, 0.3f);
            yield return new WaitForSeconds(activeDuration);

            isBlowing = false;
            SetLamp(new Color(0.18f, 0.8f, 0.35f));
            yield return new WaitForSeconds(restDuration);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!isBlowing)
        {
            return;
        }

        Rigidbody body = other.attachedRigidbody;
        ThirdPersonController controller = body != null ? body.GetComponent<ThirdPersonController>() : other.GetComponentInParent<ThirdPersonController>();
        if (controller != null)
        {
            Vector3 wind = transform.TransformDirection(localWindDirection.normalized) * windAcceleration;
            controller.AddExternalAcceleration(wind);
        }
    }

    private void SetLamp(Color color)
    {
        if (warningLamp != null)
        {
            warningLamp.material.color = color;
            warningLamp.material.EnableKeyword("_EMISSION");
            warningLamp.material.SetColor("_EmissionColor", color * 1.5f);
        }
    }

    private void CreateVisuals()
    {
        GameObject fanBody = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        fanBody.name = "Корпус вентилятора";
        fanBody.transform.SetParent(transform, false);
        fanBody.transform.localPosition = new Vector3(-2.35f, 0.3f, 0f);
        fanBody.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
        fanBody.transform.localScale = new Vector3(1.15f, 0.18f, 1.15f);
        RemoveCollider(fanBody);
        Paint(fanBody, new Color(0.18f, 0.21f, 0.24f));

        GameObject rotorObject = new GameObject("Лопасти вентилятора");
        rotorObject.transform.SetParent(transform, false);
        rotorObject.transform.localPosition = new Vector3(-2.35f, 0.3f, -0.2f);
        rotorObject.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
        rotor = rotorObject.transform;
        for (int i = 0; i < 3; i++)
        {
            GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blade.name = "Лопасть " + (i + 1);
            blade.transform.SetParent(rotor, false);
            blade.transform.localPosition = new Vector3(0f, 0.35f, 0f);
            blade.transform.localRotation = Quaternion.Euler(0f, 0f, i * 120f);
            blade.transform.localScale = new Vector3(0.14f, 0.68f, 0.1f);
            RemoveCollider(blade);
            Paint(blade, new Color(0.9f, 0.77f, 0.4f));
        }

        GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        lamp.name = "Сигнальная лампа вентилятора";
        lamp.transform.SetParent(transform, false);
        lamp.transform.localPosition = new Vector3(-2.35f, 1.18f, 0f);
        lamp.transform.localScale = Vector3.one * 0.3f;
        RemoveCollider(lamp);
        warningLamp = lamp.GetComponent<Renderer>();
        SetLamp(new Color(1f, 0.72f, 0.12f));

        for (int i = 0; i < 4; i++)
        {
            GameObject arrow = GameObject.CreatePrimitive(PrimitiveType.Cube);
            arrow.name = "Указатель воздушного потока";
            arrow.transform.SetParent(transform, false);
            arrow.transform.localPosition = new Vector3(-1.35f + i * 0.9f, 0.12f, -0.8f);
            arrow.transform.localScale = new Vector3(0.5f, 0.035f, 0.12f);
            RemoveCollider(arrow);
            Paint(arrow, new Color(0.25f, 0.8f, 0.95f));
        }
    }

    private static void RemoveCollider(GameObject target)
    {
        Collider collider = target.GetComponent<Collider>();
        if (collider != null)
        {
            Destroy(collider);
        }
    }

    private static void Paint(GameObject target, Color color)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = color;
        }
    }
}
