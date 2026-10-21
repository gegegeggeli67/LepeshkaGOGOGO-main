using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameSettings
{
    private const string VolumeKey = "Lepeshka.MasterVolume";
    private const string SensitivityKey = "Lepeshka.MouseSensitivity";
    private const string FullscreenKey = "Lepeshka.Fullscreen";
    private const string ResolutionWidthKey = "Lepeshka.ResolutionWidth";
    private const string ResolutionHeightKey = "Lepeshka.ResolutionHeight";

    private static bool listening;

    public static float MasterVolume => Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 0.8f));
    public static float MouseSensitivity => Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityKey, 2f), 0.1f, 10f);
    public static bool Fullscreen => PlayerPrefs.GetInt(FullscreenKey, 1) != 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        listening = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        ApplyDisplayAndAudio();

        if (!listening)
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            listening = true;
        }
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyMouseSensitivity();
    }

    public static void SetMasterVolume(float value)
    {
        value = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(VolumeKey, value);
        PlayerPrefs.Save();
        AudioListener.volume = value;
    }

    public static void SetMouseSensitivity(float value)
    {
        value = Mathf.Clamp(value, 0.1f, 10f);
        PlayerPrefs.SetFloat(SensitivityKey, value);
        PlayerPrefs.Save();
        ApplyMouseSensitivity();
    }

    public static void SetFullscreen(bool value)
    {
        PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
        PlayerPrefs.Save();
        Screen.fullScreenMode = value ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
    }

    public static void SetResolution(int width, int height)
    {
        if (width <= 0 || height <= 0)
            return;

        PlayerPrefs.SetInt(ResolutionWidthKey, width);
        PlayerPrefs.SetInt(ResolutionHeightKey, height);
        PlayerPrefs.Save();
        Screen.SetResolution(width, height, Fullscreen
            ? FullScreenMode.FullScreenWindow
            : FullScreenMode.Windowed);
    }

    public static Resolution[] GetAvailableResolutions()
    {
        Resolution[] source = Screen.resolutions;
        if (source == null || source.Length == 0)
            return new[] { Screen.currentResolution };

        List<Resolution> unique = new List<Resolution>();
        HashSet<string> seen = new HashSet<string>();
        foreach (Resolution resolution in source)
        {
            string key = resolution.width + "x" + resolution.height;
            if (seen.Add(key))
                unique.Add(resolution);
        }

        return unique.ToArray();
    }

    public static string GetCurrentResolutionLabel()
    {
        int width = PlayerPrefs.GetInt(ResolutionWidthKey, Screen.currentResolution.width);
        int height = PlayerPrefs.GetInt(ResolutionHeightKey, Screen.currentResolution.height);
        return width + " × " + height;
    }

    public static string CycleResolution()
    {
        Resolution[] resolutions = GetAvailableResolutions();
        if (resolutions.Length == 0)
            return GetCurrentResolutionLabel();

        int currentWidth = PlayerPrefs.GetInt(ResolutionWidthKey, Screen.currentResolution.width);
        int currentHeight = PlayerPrefs.GetInt(ResolutionHeightKey, Screen.currentResolution.height);
        int currentIndex = -1;

        for (int i = 0; i < resolutions.Length; i++)
        {
            if (resolutions[i].width == currentWidth && resolutions[i].height == currentHeight)
            {
                currentIndex = i;
                break;
            }
        }

        int nextIndex = (currentIndex + 1) % resolutions.Length;
        SetResolution(resolutions[nextIndex].width, resolutions[nextIndex].height);
        return GetCurrentResolutionLabel();
    }

    private static void ApplyDisplayAndAudio()
    {
        AudioListener.volume = MasterVolume;
        Screen.fullScreenMode = Fullscreen
            ? FullScreenMode.FullScreenWindow
            : FullScreenMode.Windowed;

        int width = PlayerPrefs.GetInt(ResolutionWidthKey, 0);
        int height = PlayerPrefs.GetInt(ResolutionHeightKey, 0);
        if (width > 0 && height > 0)
            Screen.SetResolution(width, height, Screen.fullScreenMode);
    }

    private static void ApplyMouseSensitivity()
    {
        ThirdPersonController controller = Object.FindAnyObjectByType<ThirdPersonController>();
        if (controller != null)
            controller.SetMouseSensitivity(MouseSensitivity);
    }
}
