using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CapsuleCollider))]
public sealed class GasBurner : MonoBehaviour
{
    [Header("Обжиг лепёшки")]
    [SerializeField, Min(0.1f)] private float lightToastAt = 1.6f;
    [SerializeField, Min(0.2f)] private float goldenBrownAt = 3.8f;
    [SerializeField, Min(0.3f)] private float charredAt = 6.2f;
    [SerializeField, Min(0.5f)] private float overcookedAt = 8.5f;
    [SerializeField, Min(0f)] private float coolingPerSecond = 0.85f;

    private ThirdPersonController trackedPlayer;
    private LepeshkaHeatState heatState;
    private bool playerInside;
    private float heatingSeconds;
    private int lastAnnouncedStage;

    private Transform[] animatedFlames;
    private Vector3[] flameBaseScales;
    private Vector3[] flameBasePositions;
    private Light flameLight;

    private void Awake()
    {
        GetComponent<CapsuleCollider>().isTrigger = true;
        CreateBurnerVisuals();
    }

    private void Update()
    {
        AnimateFlame();
    }

    private void OnTriggerEnter(Collider other)
    {
        TrackPlayer(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TrackPlayer(other);
    }

    private void OnTriggerExit(Collider other)
    {
        ThirdPersonController controller = FindController(other);
        if (controller == trackedPlayer)
        {
            playerInside = false;
        }
    }

    private void FixedUpdate()
    {
        if (trackedPlayer == null || !trackedPlayer.isActiveAndEnabled)
        {
            return;
        }

        float delta = Time.fixedDeltaTime;
        if (playerInside)
        {
            heatingSeconds = Mathf.Min(overcookedAt, heatingSeconds + delta);
        }
        else
        {
            heatingSeconds = Mathf.Max(0f, heatingSeconds - coolingPerSecond * delta);
        }

        EnsureHeatState();
        heatState.SetHeatLevel(heatingSeconds / overcookedAt);

        int stage = GetCookingStage();
        if (stage > lastAnnouncedStage)
        {
            ShowCookingMessage(stage);
        }
        lastAnnouncedStage = stage;

        if (playerInside && heatingSeconds >= overcookedAt)
        {
            BurnAndRespawn();
            return;
        }

        if (!playerInside && heatingSeconds <= 0.001f)
        {
            heatState.ResetAppearance();
            heatState = null;
            trackedPlayer = null;
            lastAnnouncedStage = 0;
        }
    }

    private void TrackPlayer(Collider other)
    {
        ThirdPersonController controller = FindController(other);
        if (controller == null || !controller.isActiveAndEnabled)
        {
            return;
        }

        if (trackedPlayer != controller)
        {
            if (heatState != null)
            {
                heatState.ResetAppearance();
            }

            trackedPlayer = controller;
            heatState = null;
            heatingSeconds = 0f;
            lastAnnouncedStage = 0;
        }

        if (!playerInside)
        {
            playerInside = true;
            LepeshkaLevelFlow flow = controller.GetComponent<LepeshkaLevelFlow>();
            if (flow != null)
            {
                flow.ShowStatusMessage("Газовая горелка: пересекай пламя быстро и не стой над ним.", 3f);
            }
        }
    }

    private void EnsureHeatState()
    {
        if (heatState != null || trackedPlayer == null)
        {
            return;
        }

        heatState = trackedPlayer.GetComponent<LepeshkaHeatState>();
        if (heatState == null)
        {
            heatState = trackedPlayer.gameObject.AddComponent<LepeshkaHeatState>();
        }
    }

    private int GetCookingStage()
    {
        if (heatingSeconds >= charredAt) return 3;
        if (heatingSeconds >= goldenBrownAt) return 2;
        if (heatingSeconds >= lightToastAt) return 1;
        return 0;
    }

    private void ShowCookingMessage(int stage)
    {
        if (trackedPlayer == null)
        {
            return;
        }

        LepeshkaLevelFlow flow = trackedPlayer.GetComponent<LepeshkaLevelFlow>();
        if (flow == null)
        {
            return;
        }

        switch (stage)
        {
            case 1:
                flow.ShowStatusMessage("Появилась золотистая корочка. Не задерживайся!", 2.5f);
                break;
            case 2:
                flow.ShowStatusMessage("Лепёшка хорошо подрумянилась — пора отъехать от огня.", 2.5f);
                break;
            case 3:
                flow.ShowStatusMessage("Края уже чернеют! Срочно уходи от горелки!", 2.5f);
                break;
        }
    }

    private void BurnAndRespawn()
    {
        ThirdPersonController player = trackedPlayer;
        if (player == null)
        {
            return;
        }

        if (heatState != null)
        {
            heatState.ResetAppearance();
        }

        trackedPlayer = null;
        heatState = null;
        playerInside = false;
        heatingSeconds = 0f;
        lastAnnouncedStage = 0;

        LepeshkaLevelFlow flow = player.GetComponent<LepeshkaLevelFlow>();
        if (flow != null)
        {
            flow.RespawnFromBurner();
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private static ThirdPersonController FindController(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;
        return body != null
            ? body.GetComponent<ThirdPersonController>()
            : other.GetComponentInParent<ThirdPersonController>();
    }

    private void CreateBurnerVisuals()
    {
        CreatePart(PrimitiveType.Cylinder, "Основание горелки", new Vector3(0f, 0.09f, 0f), new Vector3(1.05f, 0.09f, 1.05f), new Color(0.18f, 0.2f, 0.22f));
        CreatePart(PrimitiveType.Cylinder, "Кольцо конфорки", new Vector3(0f, 0.25f, 0f), new Vector3(0.82f, 0.08f, 0.82f), new Color(0.34f, 0.36f, 0.37f));
        CreatePart(PrimitiveType.Cylinder, "Рассекатель пламени", new Vector3(0f, 0.38f, 0f), new Vector3(0.54f, 0.06f, 0.54f), new Color(0.12f, 0.14f, 0.16f));
        CreatePart(PrimitiveType.Cube, "Регулятор газа", new Vector3(0f, 0.24f, -0.57f), new Vector3(0.28f, 0.2f, 0.16f), new Color(0.7f, 0.14f, 0.08f));

        for (int i = 0; i < 6; i++)
        {
            float angle = i * Mathf.PI * 2f / 6f;
            Vector3 portPosition = new Vector3(Mathf.Cos(angle) * 0.31f, 0.43f, Mathf.Sin(angle) * 0.31f);
            CreatePart(PrimitiveType.Capsule, "Синее газовое сопло", portPosition, new Vector3(0.09f, 0.14f, 0.09f), new Color(0.16f, 0.48f, 1f), true);
        }

        animatedFlames = new Transform[3];
        flameBaseScales = new Vector3[3];
        flameBasePositions = new Vector3[3];
        animatedFlames[0] = CreatePart(PrimitiveType.Capsule, "Жёлтая сердцевина пламени", new Vector3(0f, 0.61f, 0f), new Vector3(0.17f, 0.38f, 0.17f), new Color(1f, 0.82f, 0.2f), true).transform;
        animatedFlames[1] = CreatePart(PrimitiveType.Capsule, "Оранжевый язык пламени", new Vector3(-0.13f, 0.55f, 0.03f), new Vector3(0.21f, 0.46f, 0.21f), new Color(1f, 0.32f, 0.035f), true).transform;
        animatedFlames[2] = CreatePart(PrimitiveType.Capsule, "Второй язык пламени", new Vector3(0.14f, 0.5f, -0.04f), new Vector3(0.18f, 0.37f, 0.18f), new Color(1f, 0.55f, 0.08f), true).transform;

        for (int i = 0; i < animatedFlames.Length; i++)
        {
            flameBaseScales[i] = animatedFlames[i].localScale;
            flameBasePositions[i] = animatedFlames[i].localPosition;
        }

        CreateParticleFlame();

        GameObject lightObject = new GameObject("Тёплый свет горелки");
        lightObject.transform.SetParent(transform, false);
        lightObject.transform.localPosition = new Vector3(0f, 0.85f, 0f);
        flameLight = lightObject.AddComponent<Light>();
        flameLight.type = LightType.Point;
        flameLight.color = new Color(1f, 0.43f, 0.12f);
        flameLight.intensity = 1.8f;
        flameLight.range = 4.2f;
        flameLight.shadows = LightShadows.None;
    }

    private GameObject CreatePart(PrimitiveType type, string partName, Vector3 localPosition, Vector3 localScale, Color color, bool emissive = false)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = partName;
        part.transform.SetParent(transform, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;

        Collider collider = part.GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false;
        }

        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null)
        {
            Material material = renderer.material;
            SetMaterialColor(material, color);
            if (emissive && material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 2.2f);
            }
        }

        return part;
    }

    private void CreateParticleFlame()
    {
        GameObject flameObject = new GameObject("Живое газовое пламя — частицы");
        flameObject.transform.SetParent(transform, false);
        flameObject.transform.localPosition = new Vector3(0f, 0.42f, 0f);

        ParticleSystem particles = flameObject.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.28f, 0.55f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.0f, 1.9f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.28f);
        main.startColor = Color.white;
        main.gravityModifier = -0.15f;
        main.maxParticles = 100;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = new ParticleSystem.MinMaxCurve(45f, 70f);

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 16f;
        shape.radius = 0.13f;

        ParticleSystem.SizeOverLifetimeModule size = particles.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.55f, 1f, 0f));

        ParticleSystem.ColorOverLifetimeModule color = particles.colorOverLifetime;
        color.enabled = true;
        Gradient flameGradient = new Gradient();
        flameGradient.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(0.18f, 0.55f, 1f), 0f),
                new GradientColorKey(new Color(1f, 0.36f, 0.04f), 0.25f),
                new GradientColorKey(new Color(1f, 0.86f, 0.24f), 0.7f),
                new GradientColorKey(new Color(1f, 0.52f, 0.12f), 1f)
            },
            new[]
            {
                new GradientAlphaKey(0.95f, 0f),
                new GradientAlphaKey(0.9f, 0.72f),
                new GradientAlphaKey(0f, 1f)
            });
        color.color = new ParticleSystem.MinMaxGradient(flameGradient);

        ParticleSystemRenderer particleRenderer = particles.GetComponent<ParticleSystemRenderer>();
        particleRenderer.renderMode = ParticleSystemRenderMode.Billboard;
        Shader particleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (particleShader == null) particleShader = Shader.Find("Particles/Standard Unlit");
        if (particleShader != null)
        {
            particleRenderer.material = new Material(particleShader);
        }

        particles.Play();
    }

    private void AnimateFlame()
    {
        if (animatedFlames == null)
        {
            return;
        }

        float time = Time.time;
        for (int i = 0; i < animatedFlames.Length; i++)
        {
            float wave = Mathf.Sin(time * (15f + i * 2.1f) + i * 1.7f);
            Transform flame = animatedFlames[i];
            flame.localScale = Vector3.Scale(flameBaseScales[i], new Vector3(1f + wave * 0.1f, 1f + wave * 0.18f, 1f + wave * 0.1f));
            flame.localPosition = flameBasePositions[i] + Vector3.up * (wave * 0.035f);
            flame.localRotation = Quaternion.Euler(0f, time * (25f + i * 9f), wave * 8f);
        }

        if (flameLight != null)
        {
            flameLight.intensity = 1.7f + Mathf.Sin(time * 17f) * 0.22f + Mathf.Sin(time * 29f) * 0.1f;
        }
    }

    private static void SetMaterialColor(Material material, Color color)
    {
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
    }
}
