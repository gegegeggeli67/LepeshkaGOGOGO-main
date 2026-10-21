using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LepeshkaMenuSceneBuilder
{
    private const string MenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string ModelPath = "Assets/models/lepeshka1.blend";
    private const string CatalogPath = "Assets/Resources/LepeshkaSkinCatalog.asset";
    private const string SkinFolder = "Assets/Resources/LepeshkaSkins";
    private const string MaterialFolder = "Assets/Resources/MenuMaterials";

    [MenuItem("Tools/Lepeshka/Build Main Menu")]
    public static void BuildMainMenu()
    {
        string gameplayPath = EditorSceneManager.GetActiveScene().path;
        if (string.IsNullOrEmpty(gameplayPath) || gameplayPath == MenuScenePath)
        {
            gameplayPath = FindGameplayScenePath();
        }

        if (string.IsNullOrEmpty(gameplayPath) || !File.Exists(gameplayPath))
        {
            EditorUtility.DisplayDialog(
                "Lepeshka menu",
                "Сначала откройте и сохраните игровую сцену, затем повторите создание меню.",
                "Понятно"
            );
            return;
        }

        EnsureFolder("Assets/Resources");
        EnsureFolder(SkinFolder);
        EnsureFolder(MaterialFolder);
        EnsureFolder("Assets/Scenes");

        SkinCatalog catalog = EnsureSkinCatalog();
        Material stageMaterial = EnsureMaterial(
            MaterialFolder + "/MenuCaramel.mat",
            new Color32(169, 91, 48, 255),
            0.05f,
            0.34f
        );
        Material floorMaterial = EnsureMaterial(
            MaterialFolder + "/MenuCocoa.mat",
            new Color32(47, 32, 28, 255),
            0f,
            0.18f
        );
        Material sparkleMaterial = EnsureMaterial(
            MaterialFolder + "/MenuCream.mat",
            new Color32(255, 218, 156, 255),
            0.12f,
            0.56f
        );

        Scene gameplayScene = EditorSceneManager.GetActiveScene();
        Scene menuScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        EditorSceneManager.SetActiveScene(menuScene);

        CreateMenuWorld(menuScene, gameplayPath, catalog, stageMaterial, floorMaterial, sparkleMaterial);

        EditorSceneManager.SaveScene(menuScene, MenuScenePath);
        EditorSceneManager.CloseScene(menuScene, true);
        EditorSceneManager.SetActiveScene(gameplayScene);

        List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled && File.Exists(scene.path))
            .Where(scene => scene.path != MenuScenePath && scene.path != gameplayPath)
            .ToList();

        scenes.Insert(0, new EditorBuildSettingsScene(MenuScenePath, true));
        scenes.Insert(1, new EditorBuildSettingsScene(gameplayPath, true));
        EditorBuildSettings.scenes = scenes.ToArray();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Lepeshka main menu created. Menu is build scene 0; gameplay is build scene 1.");
        EditorUtility.DisplayDialog(
            "Меню готово",
            "Главное меню создано. В сборке оно запускается первым, игровая сцена добавлена второй. " +
            "Откройте Assets/Scenes/MainMenu.unity и нажмите Play для просмотра.",
            "ОК"
        );
    }

    private static string FindGameplayScenePath()
    {
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled && scene.path != MenuScenePath && File.Exists(scene.path))
                return scene.path;
        }

        string expected = "Assets/Lepeshka02.unity";
        return File.Exists(expected) ? expected : null;
    }

    private static void CreateMenuWorld(Scene menuScene, string gameplayPath, SkinCatalog catalog,
        Material stageMaterial, Material floorMaterial, Material sparkleMaterial)
    {
        GameObject cameraObject = new GameObject("Menu Camera");
        SceneManager.MoveGameObjectToScene(cameraObject, menuScene);
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 1.65f, -7f);
        cameraObject.transform.LookAt(new Vector3(0.6f, 0.95f, 0.3f));
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color32(42, 27, 25, 255);
        camera.fieldOfView = 48f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100f;
        cameraObject.AddComponent<AudioListener>();

        GameObject keyLightObject = new GameObject("Soft breakfast light");
        SceneManager.MoveGameObjectToScene(keyLightObject, menuScene);
        keyLightObject.transform.rotation = Quaternion.Euler(38f, -28f, 0f);
        Light keyLight = keyLightObject.AddComponent<Light>();
        keyLight.type = LightType.Directional;
        keyLight.intensity = 1.35f;
        keyLight.color = new Color32(255, 226, 190, 255);

        GameObject fillLightObject = new GameObject("Caramel fill light");
        SceneManager.MoveGameObjectToScene(fillLightObject, menuScene);
        fillLightObject.transform.position = new Vector3(2.3f, 2.4f, -1.4f);
        Light fillLight = fillLightObject.AddComponent<Light>();
        fillLight.type = LightType.Point;
        fillLight.intensity = 2.2f;
        fillLight.range = 8f;
        fillLight.color = new Color32(255, 170, 89, 255);

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Cocoa backdrop floor";
        SceneManager.MoveGameObjectToScene(floor, menuScene);
        floor.transform.position = new Vector3(0f, -0.34f, 3f);
        floor.transform.localScale = new Vector3(12f, 1f, 14f);
        floor.GetComponent<Renderer>().sharedMaterial = floorMaterial;
        Object.DestroyImmediate(floor.GetComponent<Collider>());

        GameObject stage = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        stage.name = "Caramel display plinth";
        SceneManager.MoveGameObjectToScene(stage, menuScene);
        stage.transform.position = new Vector3(1.8f, -0.17f, 0.45f);
        stage.transform.localScale = new Vector3(1.55f, 0.18f, 1.55f);
        stage.GetComponent<Renderer>().sharedMaterial = stageMaterial;
        Object.DestroyImmediate(stage.GetComponent<Collider>());

        GameObject previewRoot = new GameObject("Menu Lepeshka Preview");
        SceneManager.MoveGameObjectToScene(previewRoot, menuScene);
        previewRoot.transform.position = new Vector3(1.8f, 0.78f, 0.45f);

        GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
        GameObject modelInstance = null;
        if (modelAsset != null)
        {
            modelInstance = PrefabUtility.InstantiatePrefab(modelAsset, menuScene) as GameObject;
            if (modelInstance == null)
            {
                modelInstance = Object.Instantiate(modelAsset);
                SceneManager.MoveGameObjectToScene(modelInstance, menuScene);
            }

            modelInstance.name = "lepeshka1 visual";
            modelInstance.transform.SetParent(previewRoot.transform, false);
            modelInstance.transform.localPosition = Vector3.zero;
            modelInstance.transform.localRotation = Quaternion.identity;
        }
        else
        {
            modelInstance = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            modelInstance.name = "Temporary Lepeshka Preview";
            SceneManager.MoveGameObjectToScene(modelInstance, menuScene);
            modelInstance.transform.SetParent(previewRoot.transform, false);
            modelInstance.transform.localPosition = Vector3.zero;
            modelInstance.transform.localScale = new Vector3(0.85f, 0.18f, 0.85f);
            modelInstance.GetComponent<Renderer>().sharedMaterial = stageMaterial;
            Object.DestroyImmediate(modelInstance.GetComponent<Collider>());
            Debug.LogWarning("Could not load Assets/models/lepeshka1.blend; a temporary preview was created.");
        }

        SkinApplier previewApplier = previewRoot.AddComponent<SkinApplier>();
        previewRoot.AddComponent<MenuModelAnimator>();

        GameObject particleRoot = new GameObject("Floating sugar sparks");
        SceneManager.MoveGameObjectToScene(particleRoot, menuScene);
        particleRoot.transform.position = new Vector3(1.8f, 0.95f, 0.45f);
        particleRoot.AddComponent<MenuAtmosphere>();

        for (int i = 0; i < 7; i++)
        {
            float angle = i * Mathf.PI * 2f / 7f;
            float radius = 1.18f + (i % 2) * 0.18f;
            GameObject spark = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            spark.name = "Sugar spark " + (i + 1);
            SceneManager.MoveGameObjectToScene(spark, menuScene);
            spark.transform.SetParent(particleRoot.transform, false);
            spark.transform.localPosition = new Vector3(Mathf.Cos(angle) * radius, 0.25f + (i % 3) * 0.2f, Mathf.Sin(angle) * radius * 0.35f);
            spark.transform.localScale = Vector3.one * (0.055f + (i % 3) * 0.018f);
            spark.GetComponent<Renderer>().sharedMaterial = sparkleMaterial;
            Object.DestroyImmediate(spark.GetComponent<Collider>());
        }

        GameObject menuRoot = new GameObject("Lepeshka Menu");
        SceneManager.MoveGameObjectToScene(menuRoot, menuScene);
        LepeshkaMenu menu = menuRoot.AddComponent<LepeshkaMenu>();
        menu.Configure(catalog, previewApplier, Path.GetFileNameWithoutExtension(gameplayPath));
    }

    private static SkinCatalog EnsureSkinCatalog()
    {
        SkinCatalog catalog = AssetDatabase.LoadAssetAtPath<SkinCatalog>(CatalogPath);
        if (catalog == null)
        {
            catalog = ScriptableObject.CreateInstance<SkinCatalog>();
            AssetDatabase.CreateAsset(catalog, CatalogPath);
        }

        if (catalog.Skins.Count == 0)
        {
            LepeshkaSkin[] defaults =
            {
                EnsureSkin("Classic", "classic", "Классическая", "Румяная классика — с неё начинается каждое большое путешествие.", "Обычный", Color.white, 0, true),
                EnsureSkin("Golden", "golden", "Золотая", "Сияет ярче утреннего солнца и пахнет победой.", "Редкий", new Color(1f, 0.74f, 0.31f, 1f), 5, false),
                EnsureSkin("Fire", "fire", "Огненная", "Для тех, кто проходит уровень на полной скорости.", "Эпический", new Color(1f, 0.43f, 0.23f, 1f), 10, false),
                EnsureSkin("Ice", "ice", "Ледяная", "Прохладный стиль для горячих прыжков.", "Редкий", new Color(0.60f, 0.84f, 1f, 1f), 15, false),
                EnsureSkin("Neon", "neon", "Неоновая", "Яркий ночной свет для самых смелых маршрутов.", "Легендарный", new Color(0.83f, 0.54f, 1f, 1f), 25, false)
            };

            SerializedObject serialized = new SerializedObject(catalog);
            SerializedProperty list = serialized.FindProperty("skins");
            list.arraySize = defaults.Length;
            for (int i = 0; i < defaults.Length; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = defaults[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
        }

        return catalog;
    }

    private static LepeshkaSkin EnsureSkin(string fileName, string id, string displayName,
        string description, string rarity, Color tint, int requiredCoins, bool unlockedByDefault)
    {
        string path = SkinFolder + "/" + fileName + ".asset";
        LepeshkaSkin skin = AssetDatabase.LoadAssetAtPath<LepeshkaSkin>(path);
        if (skin == null)
        {
            skin = ScriptableObject.CreateInstance<LepeshkaSkin>();
            AssetDatabase.CreateAsset(skin, path);
        }

        SerializedObject serialized = new SerializedObject(skin);
        serialized.FindProperty("id").stringValue = id;
        serialized.FindProperty("displayName").stringValue = displayName;
        serialized.FindProperty("description").stringValue = description;
        serialized.FindProperty("rarity").stringValue = rarity;
        serialized.FindProperty("tint").colorValue = tint;
        serialized.FindProperty("requiredCoins").intValue = requiredCoins;
        serialized.FindProperty("unlockedByDefault").boolValue = unlockedByDefault;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(skin);
        return skin;
    }

    private static Material EnsureMaterial(string path, Color color, float metallic, float smoothness)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null)
            return material;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");

        material = new Material(shader);
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);
        if (material.HasProperty("_Metallic"))
            material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", smoothness);

        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
        string folderName = Path.GetFileName(path);
        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);

        if (!string.IsNullOrEmpty(parent))
            AssetDatabase.CreateFolder(parent, folderName);
    }
}
