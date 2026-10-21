using UnityEngine;

[DisallowMultipleComponent]
public sealed class LepeshkaExamLevelBuilder : MonoBehaviour
{
    private Transform dressingRoot;
    private bool built;

    private void Start()
    {
        if (built)
        {
            return;
        }
        built = true;

        GameObject root = new GameObject("Level_01_ExamOfRoundness_Runtime");
        dressingRoot = root.transform;
        PrepareExistingCourse();
        BuildStartAndCollectibles();
        BuildSafetyAndOptionalRoute();
        BuildBurnerAndGuidance();
        PlaceCheckpointAndFinish();
    }

    private void PrepareExistingCourse()
    {
        // Keep the authored course, but make the first few steps safe and the two
        // advertised jumps match the controller's existing 5/9 m/s jump speeds.
        SetPlatform("Cube", new Vector3(0.5f, 0.35f, 0.5f), new Vector3(5.2f, 0.1657f, 4.55f));
        SetPlatform("Cube (2)", new Vector3(0.5f, 0.35f, 4.89f), new Vector3(3.8f, 0.1657f, 2.4f));
        SetPlatform("Cube (4)", new Vector3(0.5f, 0.35f, 7.89f), new Vector3(3.8f, 0.1657f, 2.2f));
        SetPlatform("Cube (5)", new Vector3(0.5f, 1.26f, 10.84f), new Vector3(3.8f, 0.1657f, 1.7064f));

        // Move the blockout obstacle off the spawn so the safe start stays safe.
        // Keep it as a small, avoidable hazard near the short-jump approach.
        GameObject starterObstacle = GameObject.Find("Cube (1)");
        if (starterObstacle != null)
        {
            starterObstacle.transform.position = new Vector3(2.15f, 0.85f, 8.25f);
            starterObstacle.transform.localScale = new Vector3(0.5f, 0.8f, 0.5f);
        }

        // Give the long jump a fair landing margin and widen the fan/checkpoint approach.
        SetPlatform("Cube (21)", new Vector3(1.12f, 18.25f, 19.9f), new Vector3(3.1f, 0.1435f, 3.8f));
        SetPlatform("Cube (22)", new Vector3(1.12f, 18.25f, 9.12f), new Vector3(3.1f, 0.1435f, 3.8f));
        SetPlatform("Cube (23)", new Vector3(3.11f, 18.25f, 5.15f), new Vector3(3.8f, 0.1435f, 3.5357f));
        SetPlatform("Cube (24)", new Vector3(-0.61f, 18.25f, 5.15f), new Vector3(3.8f, 0.1435f, 3.5357f));
        SetPlatform("Cube (25)", new Vector3(1.12f, 18.25f, 0.95f), new Vector3(3.2f, 0.1435f, 2.8f));
        SetPlatform("Cube (26)", new Vector3(1.12f, 19.24f, -2.8f), new Vector3(3.1f, 0.1435f, 3.0f));
        SetPlatform("Cube (27)", new Vector3(1.1f, 20.22f, -7.1f), new Vector3(3.1f, 0.1657f, 4.3281f));
        SetPlatform("Cube (28)", new Vector3(1.07f, 20.98f, -8.67f), new Vector3(3.2f, 0.12f, 2.8f));

        CreateBlock("Safe connector A", new Vector3(0.5f, 0.35f, 3.25f), new Vector3(3.8f, 0.16f, 1.55f), new Color(0.83f, 0.79f, 0.66f));
        CreateBlock("Safe connector B", new Vector3(0.5f, 0.35f, 6.38f), new Vector3(3.8f, 0.16f, 1.35f), new Color(0.83f, 0.79f, 0.66f));
    }

    private void BuildStartAndCollectibles()
    {
        LepeshkaLevelSign.Create(dressingRoot, "Табличка: экзамен", "ЭКЗАМЕН НА КРУГЛОСТЬ\nWASD — ход · мышь — камера\nSpace — короткий прыжок\nДва быстрых Space — высокий", new Vector3(-1.0f, 1.9f, 1.65f), Quaternion.Euler(0f, 180f, 0f));

        float[] seedZ = { 0.6f, 1.8f, 3.2f, 4.7f, 6.3f, 7.55f };
        for (int i = 0; i < seedZ.Length; i++)
        {
            CreateSeed(new Vector3(0.5f + (i % 2 == 0 ? -0.75f : 0.75f), 0.58f, seedZ[i]), i + 1);
        }

        LepeshkaLevelSign.Create(dressingRoot, "Короткий тест", "КОРОТКИЙ ПРЫЖОК\nSpace — один раз", new Vector3(-1.0f, 1.9f, 8.7f), Quaternion.Euler(0f, 180f, 0f));
        CreateLanding("Зачёт короткого прыжка", new Vector3(0.5f, 2.05f, 10.84f), new Vector3(3.2f, 1.3f, 1.25f), "Прыжок принят. Комиссия не возражает.");
    }

    private void BuildSafetyAndOptionalRoute()
    {
        CreateBlock("Страховочная площадка короткого прыжка", new Vector3(0.5f, -1.55f, 10.3f), new Vector3(7.5f, 0.22f, 8.5f), new Color(0.42f, 0.64f, 0.68f));
        CreateBlock("Страховочная площадка длинного прыжка", new Vector3(1.12f, 14.8f, 15.0f), new Vector3(7.5f, 0.22f, 15.5f), new Color(0.37f, 0.54f, 0.62f));

        CreateBlock("Площадка необязательной пружины", new Vector3(8.0f, 9.02f, 15.92f), new Vector3(3.0f, 0.1657f, 3.2f), new Color(0.88f, 0.72f, 0.34f));
        GameObject spring = new GameObject("Необязательная пружина: служебный лифт");
        spring.transform.SetParent(dressingRoot, false);
        spring.transform.position = new Vector3(8.0f, 9.52f, 15.92f);
        BoxCollider springTrigger = spring.AddComponent<BoxCollider>();
        springTrigger.size = new Vector3(2.2f, 1.5f, 2.2f);
        spring.AddComponent<JumpPad>();
        CreateSpringVisual(spring.transform);
        LepeshkaLevelSign.Create(dressingRoot, "Пружина", "СЛУЖЕБНЫЙ ЛИФТ\nНаступи — пружина подбросит", new Vector3(8.0f, 10.55f, 17.5f), Quaternion.Euler(0f, 180f, 0f));

        LepeshkaLevelSign.Create(dressingRoot, "Длинный прыжок", "ДЛИННЫЙ ПРЫЖОК\nДважды быстро нажми Space\nДождись приземления", new Vector3(1.12f, 19.9f, 21.0f), Quaternion.identity);
    }

    private void BuildBurnerAndGuidance()
    {
        CreateHint("Предупреждение горелки", new Vector3(1.15f, 19.0f, 6.65f), new Vector3(3.6f, 1.7f, 1.4f), "Пламя постепенно поджаривает лепёшку. Не задерживайся над огнём.");
        LepeshkaLevelSign.Create(dressingRoot, "Проверка румяности", "ГАЗОВАЯ ГОРЕЛКА\nПересекай быстро\nОтъедь от огня, чтобы остыть", new Vector3(-1.3f, 19.9f, 6.3f), Quaternion.identity);

        GameObject burner = new GameObject("Газовая горелка — испытание на румяность");
        burner.transform.SetParent(dressingRoot, false);
        burner.transform.position = new Vector3(1.15f, 18.32f, 5.15f);
        CapsuleCollider fireZone = burner.AddComponent<CapsuleCollider>();
        fireZone.isTrigger = true;
        fireZone.direction = 1;
        fireZone.center = new Vector3(0f, 1.05f, 0f);
        fireZone.height = 2.3f;
        fireZone.radius = 0.82f;
        burner.AddComponent<GasBurner>();

        // Long-jump instructions are also shown on the HUD as the player reaches the takeoff.
        CreateHint("Пауза перед финальной печатью", new Vector3(1.12f, 18.95f, -0.05f), new Vector3(2.8f, 1.6f, 0.7f), "Контрольная печать впереди. Дальше — финальный прыжок.");
        LepeshkaLevelSign.Create(dressingRoot, "Последний прыжок", "ФИНАЛЬНЫЙ ПРЫЖОК\nКонтрольная печать впереди", new Vector3(1.12f, 19.85f, -0.15f), Quaternion.identity);
    }

    private void PlaceCheckpointAndFinish()
    {
        GameObject checkpoint = GameObject.Find("Печать контрольной точки");
        if (checkpoint != null)
        {
            checkpoint.transform.position = new Vector3(1.12f, 18.68f, 0.95f);
            BoxCollider trigger = checkpoint.GetComponent<BoxCollider>();
            if (trigger != null)
            {
                trigger.size = new Vector3(2.8f, 1.25f, 2.45f);
            }
        }

        GameObject finish = GameObject.Find("Золотая печать — финиш проверки");
        if (finish != null)
        {
            BoxCollider trigger = finish.GetComponent<BoxCollider>();
            if (trigger != null)
            {
                trigger.size = new Vector3(2.8f, 1.35f, 2.4f);
            }
        }
    }

    private void CreateHint(string objectName, Vector3 position, Vector3 size, string message)
    {
        GameObject markerObject = new GameObject(objectName);
        markerObject.transform.SetParent(dressingRoot, false);
        markerObject.transform.position = position;
        BoxCollider trigger = markerObject.AddComponent<BoxCollider>();
        trigger.size = size;
        trigger.isTrigger = true;
        markerObject.AddComponent<LepeshkaLevelMarker>().Configure(LepeshkaMarkerType.Hint, message);
    }

    private void CreateLanding(string objectName, Vector3 position, Vector3 size, string message)
    {
        GameObject markerObject = new GameObject(objectName);
        markerObject.transform.SetParent(dressingRoot, false);
        markerObject.transform.position = position;
        BoxCollider trigger = markerObject.AddComponent<BoxCollider>();
        trigger.size = size;
        trigger.isTrigger = true;
        markerObject.AddComponent<LepeshkaLevelMarker>().Configure(LepeshkaMarkerType.Landing, message);
    }

    private void CreateSeed(Vector3 position, int index)
    {
        GameObject seed = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        seed.name = "Семечко " + index.ToString("00");
        seed.transform.SetParent(dressingRoot, false);
        seed.transform.position = position;
        seed.transform.localScale = new Vector3(0.38f, 0.2f, 0.28f);
        SphereCollider collider = seed.GetComponent<SphereCollider>();
        collider.isTrigger = true;
        collider.radius = 0.75f;
        seed.AddComponent<SeedItem>();
        try
        {
            seed.tag = "coin";
        }
        catch (UnityException)
        {
            Debug.LogError("Для семян нужен существующий тег coin.", seed);
        }
        seed.GetComponent<Renderer>().material.color = new Color(0.88f, 0.58f, 0.2f);
    }

    private void CreateSpringVisual(Transform spring)
    {
        for (int i = 0; i < 4; i++)
        {
            GameObject coil = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            coil.name = "Виток пружины";
            coil.transform.SetParent(spring, false);
            coil.transform.localPosition = new Vector3(0f, -0.3f + i * 0.18f, 0f);
            coil.transform.localScale = new Vector3(0.52f, 0.055f, 0.52f);
            RemoveCollider(coil);
            coil.GetComponent<Renderer>().material.color = i % 2 == 0
                ? new Color(1f, 0.54f, 0.12f)
                : new Color(0.94f, 0.84f, 0.35f);
        }

        GameObject cap = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cap.name = "Площадка пружины";
        cap.transform.SetParent(spring, false);
        cap.transform.localPosition = new Vector3(0f, 0.45f, 0f);
        cap.transform.localScale = new Vector3(0.95f, 0.09f, 0.95f);
        RemoveCollider(cap);
        cap.GetComponent<Renderer>().material.color = new Color(0.94f, 0.5f, 0.12f);
    }

    private void SetPlatform(string objectName, Vector3 position, Vector3 scale)
    {
        GameObject platform = GameObject.Find(objectName);
        if (platform == null)
        {
            Debug.LogWarning("Не найдена платформа блокинга: " + objectName);
            return;
        }
        platform.transform.position = position;
        platform.transform.localScale = scale;
    }

    private void CreateBlock(string objectName, Vector3 position, Vector3 scale, Color color)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = objectName;
        block.transform.SetParent(dressingRoot, false);
        block.transform.position = position;
        block.transform.localScale = scale;
        Renderer renderer = block.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = color;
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
}
