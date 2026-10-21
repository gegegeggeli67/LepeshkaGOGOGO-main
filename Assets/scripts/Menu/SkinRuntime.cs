using UnityEngine;
using UnityEngine.SceneManagement;

public static class SkinRuntime
{
    private static bool listening;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        listening = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (listening)
            return;

        SceneManager.sceneLoaded += OnSceneLoaded;
        listening = true;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu")
            return;

        ThirdPersonController player = Object.FindAnyObjectByType<ThirdPersonController>();
        if (player == null)
            return;

        SkinCatalog catalog = Resources.Load<SkinCatalog>("LepeshkaSkinCatalog");
        if (catalog == null)
            return;

        LepeshkaSkin skin = catalog.GetSelectedOrFirstUnlocked();
        if (skin == null)
            return;

        SkinApplier applier = player.GetComponent<SkinApplier>();
        if (applier == null)
            applier = player.gameObject.AddComponent<SkinApplier>();

        applier.Apply(skin);
    }
}
