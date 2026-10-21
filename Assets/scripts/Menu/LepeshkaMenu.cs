using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class LepeshkaMenu : MonoBehaviour
{
    [SerializeField] private SkinCatalog skinCatalog;
    [SerializeField] private SkinApplier previewApplier;
    [SerializeField] private string gameplaySceneName = "Lepeshka02";

    private static readonly Color Cocoa = new Color32(43, 29, 24, 248);
    private static readonly Color CocoaLight = new Color32(68, 45, 34, 250);
    private static readonly Color Caramel = new Color32(202, 115, 54, 255);
    private static readonly Color CaramelBright = new Color32(239, 157, 75, 255);
    private static readonly Color Cream = new Color32(250, 235, 207, 255);
    private static readonly Color MutedCream = new Color32(212, 190, 157, 255);
    private static readonly Color LockedRed = new Color32(191, 97, 74, 255);

    private CanvasGroup canvasGroup;
    private CanvasGroup mainPageGroup;
    private CanvasGroup skinsPageGroup;
    private CanvasGroup settingsPageGroup;
    private CanvasGroup currentPageGroup;
    private Coroutine pageTransition;
    private Coroutine rootFade;

    private Text walletText;
    private Text skinNameText;
    private Text skinDescriptionText;
    private Text skinMetaText;
    private Text skinStatusText;
    private Text skinActionText;
    private Text volumeValueText;
    private Text sensitivityValueText;
    private Text fullscreenButtonText;
    private Text resolutionButtonText;
    private Text feedbackText;

    private Button skinActionButton;
    private Slider volumeSlider;
    private Slider sensitivitySlider;

    private int skinIndex;
    private bool busy;

    public void Configure(SkinCatalog catalog, SkinApplier preview, string gameSceneName)
    {
        skinCatalog = catalog;
        previewApplier = preview;
        gameplaySceneName = gameSceneName;
    }

    private void Awake()
    {
        if (skinCatalog == null)
            skinCatalog = Resources.Load<SkinCatalog>("LepeshkaSkinCatalog");

        EnsureEventSystem();
        BuildInterface();
        GameProgress.TotalCoinsChanged += HandleCoinsChanged;
    }

    private void Start()
    {
        RefreshWallet();
        RefreshSkinPage();

        if (previewApplier != null && skinCatalog != null)
            previewApplier.Apply(skinCatalog.GetSelectedOrFirstUnlocked());

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = true;
        rootFade = StartCoroutine(FadeCanvas(1f, 0.55f, true));
    }

    private void OnDestroy()
    {
        GameProgress.TotalCoinsChanged -= HandleCoinsChanged;
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame &&
            currentPageGroup != mainPageGroup)
        {
            ShowMainPage();
        }
    }

    private void EnsureEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null)
            return;

        GameObject eventSystemObject = new GameObject("Menu Event System");
        eventSystemObject.AddComponent<EventSystem>();
        var inputModule = eventSystemObject.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        inputModule.AssignDefaultActions();
    }

    private void BuildInterface()
    {
        GameObject canvasObject = new GameObject(
            "Menu Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster),
            typeof(CanvasGroup)
        );

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasGroup = canvasObject.GetComponent<CanvasGroup>();
        CreateImage("Warm screen tint", canvasObject.transform,
            new Vector2(0f, 0f), new Vector2(1f, 1f),
            new Color(0.11f, 0.065f, 0.045f, 0.27f), false);

        RectTransform panelRect = CreateRect(
            "Menu panel",
            canvasObject.transform,
            new Vector2(0.035f, 0.055f),
            new Vector2(0.47f, 0.945f)
        );
        Image panelImage = panelRect.gameObject.AddComponent<Image>();
        panelImage.sprite = GetRoundedSprite();
        panelImage.type = Image.Type.Sliced;
        panelImage.color = Cocoa;
        panelImage.raycastTarget = false;

        CreateImage("Caramel edge", panelRect,
            new Vector2(0.985f, 0.04f), new Vector2(1f, 0.96f),
            Caramel, false);

        mainPageGroup = CreatePage("Main page", panelRect, true);
        skinsPageGroup = CreatePage("Skins page", panelRect, false);
        settingsPageGroup = CreatePage("Settings page", panelRect, false);
        currentPageGroup = mainPageGroup;

        BuildMainPage(mainPageGroup.transform);
        BuildSkinsPage(skinsPageGroup.transform);
        BuildSettingsPage(settingsPageGroup.transform);

        Text rightCaption = CreateText(
            canvasObject.transform,
            "ТВОЯ ЛЕПЁШКА. ТВОИ ПРАВИЛА.",
            new Vector2(0.57f, 0.08f),
            new Vector2(0.96f, 0.13f),
            22,
            Cream,
            TextAnchor.MiddleRight,
            FontStyle.Bold
        );
        rightCaption.fontStyle = FontStyle.Bold;

        CreateText(
            canvasObject.transform,
            "КАТИСЬ  •  ПРЫГАЙ  •  СОБИРАЙ",
            new Vector2(0.57f, 0.045f),
            new Vector2(0.96f, 0.085f),
            15,
            MutedCream,
            TextAnchor.MiddleRight
        );
    }

    private void BuildMainPage(Transform page)
    {
        CreateText(page, "МЯГКО. РУМЯНО. ПО ПРОТОКОЛУ.",
            new Vector2(0.09f, 0.88f), new Vector2(0.92f, 0.95f),
            16, CaramelBright, TextAnchor.MiddleLeft, FontStyle.Bold);

        Text title = CreateText(page, "ЛЕПЁШКА\nGOGOGO",
            new Vector2(0.075f, 0.69f), new Vector2(0.93f, 0.89f),
            54, Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
        title.lineSpacing = 0.9f;
        title.gameObject.AddComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.35f);

        CreateText(page, "Экзамен начинается с прыжка. Отказ фиксируется комиссией.",
            new Vector2(0.09f, 0.64f), new Vector2(0.92f, 0.70f),
            17, MutedCream, TextAnchor.MiddleLeft);

        AddButton(page, "PLAY", "ИГРАТЬ",
            new Vector2(0.09f, 0.525f), new Vector2(0.91f, 0.615f),
            StartGame, true, 22);
        AddButton(page, "SKINS", "СКИНЫ",
            new Vector2(0.09f, 0.415f), new Vector2(0.91f, 0.505f),
            ShowSkinsPage, false, 19);
        AddButton(page, "SETTINGS", "НАСТРОЙКИ",
            new Vector2(0.09f, 0.305f), new Vector2(0.91f, 0.395f),
            ShowSettingsPage, false, 19);
        AddButton(page, "EXIT", "ВЫХОД",
            new Vector2(0.09f, 0.195f), new Vector2(0.91f, 0.285f),
            ExitGame, false, 19);

        walletText = CreateText(page, "СЕМЕЧКИ  0",
            new Vector2(0.09f, 0.075f), new Vector2(0.91f, 0.15f),
            16, CaramelBright, TextAnchor.MiddleLeft, FontStyle.Bold);

        feedbackText = CreateText(page, string.Empty,
            new Vector2(0.09f, 0.025f), new Vector2(0.91f, 0.075f),
            13, MutedCream, TextAnchor.MiddleLeft);
    }

    private void BuildSkinsPage(Transform page)
    {
        CreateText(page, "ГАРДЕРОБ ПУТЕШЕСТВЕННИКА",
            new Vector2(0.09f, 0.86f), new Vector2(0.92f, 0.95f),
            16, CaramelBright, TextAnchor.MiddleLeft, FontStyle.Bold);

        CreateText(page, "СКИНЫ",
            new Vector2(0.09f, 0.76f), new Vector2(0.91f, 0.87f),
            42, Cream, TextAnchor.MiddleLeft, FontStyle.Bold);

        skinNameText = CreateText(page, string.Empty,
            new Vector2(0.21f, 0.63f), new Vector2(0.79f, 0.73f),
            27, Cream, TextAnchor.MiddleCenter, FontStyle.Bold);

        skinMetaText = CreateText(page, string.Empty,
            new Vector2(0.20f, 0.57f), new Vector2(0.80f, 0.63f),
            15, CaramelBright, TextAnchor.MiddleCenter, FontStyle.Bold);

        skinDescriptionText = CreateText(page, string.Empty,
            new Vector2(0.13f, 0.47f), new Vector2(0.87f, 0.57f),
            16, MutedCream, TextAnchor.MiddleCenter);

        skinStatusText = CreateText(page, string.Empty,
            new Vector2(0.12f, 0.405f), new Vector2(0.88f, 0.47f),
            15, Cream, TextAnchor.MiddleCenter, FontStyle.Bold);

        AddButton(page, "Previous skin", "‹",
            new Vector2(0.09f, 0.37f), new Vector2(0.22f, 0.49f),
            () => ChangeSkin(-1), false, 42);
        AddButton(page, "Next skin", "›",
            new Vector2(0.78f, 0.37f), new Vector2(0.91f, 0.49f),
            () => ChangeSkin(1), false, 42);

        skinActionButton = AddButton(page, "Select skin", "ВЫБРАТЬ СКИН",
            new Vector2(0.12f, 0.255f), new Vector2(0.88f, 0.345f),
            SelectCurrentSkin, true, 19);
        skinActionText = skinActionButton.GetComponentInChildren<Text>();

        AddButton(page, "Back to menu", "НАЗАД",
            new Vector2(0.12f, 0.125f), new Vector2(0.88f, 0.215f),
            ShowMainPage, false, 18);

        CreateText(page, "Превью вращается автоматически",
            new Vector2(0.12f, 0.045f), new Vector2(0.88f, 0.10f),
            13, MutedCream, TextAnchor.MiddleCenter);
    }

    private void BuildSettingsPage(Transform page)
    {
        CreateText(page, "ПОДСТРОЙ ИГРУ ПОД СЕБЯ",
            new Vector2(0.09f, 0.86f), new Vector2(0.92f, 0.95f),
            16, CaramelBright, TextAnchor.MiddleLeft, FontStyle.Bold);

        CreateText(page, "НАСТРОЙКИ",
            new Vector2(0.09f, 0.76f), new Vector2(0.91f, 0.87f),
            38, Cream, TextAnchor.MiddleLeft, FontStyle.Bold);

        CreateText(page, "Общая громкость",
            new Vector2(0.10f, 0.66f), new Vector2(0.66f, 0.72f),
            16, Cream, TextAnchor.MiddleLeft);
        volumeValueText = CreateText(page, string.Empty,
            new Vector2(0.68f, 0.66f), new Vector2(0.90f, 0.72f),
            16, CaramelBright, TextAnchor.MiddleRight, FontStyle.Bold);
        volumeSlider = CreateSlider(page, "Master volume",
            new Vector2(0.10f, 0.60f), new Vector2(0.90f, 0.65f),
            0f, 1f, GameSettings.MasterVolume);
        volumeSlider.onValueChanged.AddListener(value =>
        {
            GameSettings.SetMasterVolume(value);
            volumeValueText.text = Mathf.RoundToInt(value * 100f) + "%";
        });
        volumeValueText.text = Mathf.RoundToInt(GameSettings.MasterVolume * 100f) + "%";

        CreateText(page, "Чувствительность мыши",
            new Vector2(0.10f, 0.51f), new Vector2(0.66f, 0.57f),
            16, Cream, TextAnchor.MiddleLeft);
        sensitivityValueText = CreateText(page, string.Empty,
            new Vector2(0.68f, 0.51f), new Vector2(0.90f, 0.57f),
            16, CaramelBright, TextAnchor.MiddleRight, FontStyle.Bold);
        sensitivitySlider = CreateSlider(page, "Mouse sensitivity",
            new Vector2(0.10f, 0.45f), new Vector2(0.90f, 0.50f),
            0.5f, 6f, GameSettings.MouseSensitivity);
        sensitivitySlider.onValueChanged.AddListener(value =>
        {
            GameSettings.SetMouseSensitivity(value);
            sensitivityValueText.text = value.ToString("0.0");
        });
        sensitivityValueText.text = GameSettings.MouseSensitivity.ToString("0.0");

        fullscreenButtonText = CreateText(page, string.Empty,
            new Vector2(0.10f, 0.355f), new Vector2(0.63f, 0.415f),
            16, Cream, TextAnchor.MiddleLeft);
        AddButton(page, "Fullscreen toggle", string.Empty,
            new Vector2(0.68f, 0.355f), new Vector2(0.90f, 0.415f),
            ToggleFullscreen, false, 14);
        Button fullscreenButton = page.Find("Fullscreen toggle").GetComponent<Button>();
        Text fullscreenLabel = fullscreenButton.GetComponentInChildren<Text>();
        fullscreenButtonText.text = "Полный экран";
        fullscreenLabel.text = GameSettings.Fullscreen ? "ВКЛ." : "ВЫКЛ.";
        fullscreenLabel.fontSize = 14;

        CreateText(page, "Разрешение",
            new Vector2(0.10f, 0.265f), new Vector2(0.60f, 0.325f),
            16, Cream, TextAnchor.MiddleLeft);
        AddButton(page, "Resolution cycle", string.Empty,
            new Vector2(0.62f, 0.265f), new Vector2(0.90f, 0.325f),
            CycleResolution, false, 14);
        resolutionButtonText = page.Find("Resolution cycle").GetComponentInChildren<Text>();
        resolutionButtonText.text = GameSettings.GetCurrentResolutionLabel();
        resolutionButtonText.fontSize = 13;

        CreateText(page, "Громкость управляет всем звуком игры.",
            new Vector2(0.10f, 0.18f), new Vector2(0.90f, 0.23f),
            13, MutedCream, TextAnchor.MiddleLeft);

        AddButton(page, "Settings back", "НАЗАД",
            new Vector2(0.12f, 0.075f), new Vector2(0.88f, 0.155f),
            ShowMainPage, false, 18);
    }

    private CanvasGroup CreatePage(string name, Transform parent, bool active)
    {
        RectTransform rect = CreateRect(name, parent, Vector2.zero, Vector2.one);
        CanvasGroup group = rect.gameObject.AddComponent<CanvasGroup>();
        group.alpha = active ? 1f : 0f;
        group.interactable = active;
        group.blocksRaycasts = active;
        rect.gameObject.SetActive(active);
        return group;
    }

    private RectTransform CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject instance = new GameObject(name, typeof(RectTransform));
        instance.transform.SetParent(parent, false);

        RectTransform rect = instance.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;
        return rect;
    }

    private Image CreateImage(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        Color color, bool raycastTarget)
    {
        RectTransform rect = CreateRect(name, parent, anchorMin, anchorMax);
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = GetRoundedSprite();
        image.type = Image.Type.Sliced;
        image.color = color;
        image.raycastTarget = raycastTarget;
        return image;
    }

    private Text CreateText(Transform parent, string value, Vector2 anchorMin, Vector2 anchorMax,
        int fontSize, Color color, TextAnchor alignment, FontStyle fontStyle = FontStyle.Normal)
    {
        RectTransform rect = CreateRect("Text", parent, anchorMin, anchorMax);
        Text text = rect.gameObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = value;
        text.fontSize = fontSize;
        text.color = color;
        text.fontStyle = fontStyle;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = Mathf.Max(11, fontSize - 8);
        text.resizeTextMaxSize = fontSize;
        text.raycastTarget = false;
        return text;
    }

    private Button AddButton(Transform parent, string name, string label,
        Vector2 anchorMin, Vector2 anchorMax, UnityAction action, bool primary, int fontSize)
    {
        Image image = CreateImage(name, parent, anchorMin, anchorMax,
            primary ? Caramel : CocoaLight, true);
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(action);

        Color hover = primary ? CaramelBright : new Color32(105, 67, 47, 255);
        Color pressed = primary ? new Color32(173, 91, 43, 255) : new Color32(53, 36, 29, 255);
        image.gameObject.AddComponent<MenuButtonFx>().Configure(
            image,
            primary ? Caramel : CocoaLight,
            hover,
            pressed
        );

        Text text = CreateText(image.transform, label,
            Vector2.zero, Vector2.one, fontSize, Cream, TextAnchor.MiddleCenter, FontStyle.Bold);
        text.name = "Label";
        return button;
    }

    private Slider CreateSlider(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
        float minValue, float maxValue, float value)
    {
        RectTransform sliderRect = CreateRect(name, parent, anchorMin, anchorMax);
        Image track = sliderRect.gameObject.AddComponent<Image>();
        track.sprite = GetRoundedSprite();
        track.type = Image.Type.Sliced;
        track.color = new Color32(91, 67, 53, 255);
        track.raycastTarget = false;

        Slider slider = sliderRect.gameObject.AddComponent<Slider>();
        slider.minValue = minValue;
        slider.maxValue = maxValue;
        slider.value = value;
        slider.direction = Slider.Direction.LeftToRight;

        RectTransform fillArea = CreateRect("Fill Area", sliderRect, Vector2.zero, Vector2.one);
        fillArea.offsetMin = new Vector2(5f, 5f);
        fillArea.offsetMax = new Vector2(-5f, -5f);

        RectTransform fillRect = CreateRect("Fill", fillArea, Vector2.zero, Vector2.one);
        Image fillImage = fillRect.gameObject.AddComponent<Image>();
        fillImage.sprite = GetRoundedSprite();
        fillImage.type = Image.Type.Sliced;
        fillImage.color = Caramel;
        fillImage.raycastTarget = false;

        RectTransform handleArea = CreateRect("Handle Slide Area", sliderRect, Vector2.zero, Vector2.one);
        handleArea.offsetMin = new Vector2(8f, 0f);
        handleArea.offsetMax = new Vector2(-8f, 0f);

        RectTransform handleRect = CreateRect("Handle", handleArea,
            new Vector2(0f, 0f), new Vector2(0f, 1f));
        handleRect.sizeDelta = new Vector2(20f, 0f);
        Image handleImage = handleRect.gameObject.AddComponent<Image>();
        handleImage.sprite = GetRoundedSprite();
        handleImage.type = Image.Type.Sliced;
        handleImage.color = Cream;

        slider.fillRect = fillRect;
        slider.handleRect = handleRect;
        slider.targetGraphic = handleImage;
        slider.transition = Selectable.Transition.None;
        return slider;
    }

    private static Sprite roundedSprite;
    private static Texture2D roundedTexture;

    private static Sprite GetRoundedSprite()
    {
        if (roundedSprite != null)
            return roundedSprite;

        const int size = 64;
        const float cornerRadius = 14f;
        roundedTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        roundedTexture.name = "Runtime rounded UI sprite";
        roundedTexture.filterMode = FilterMode.Bilinear;
        roundedTexture.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(0f, Mathf.Abs(x - (size - 1) * 0.5f) - ((size - 1) * 0.5f - cornerRadius));
                float dy = Mathf.Max(0f, Mathf.Abs(y - (size - 1) * 0.5f) - ((size - 1) * 0.5f - cornerRadius));
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = 1f - Mathf.SmoothStep(cornerRadius - 1f, cornerRadius + 1f, distance);
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        roundedTexture.SetPixels(pixels);
        roundedTexture.Apply(false, true);
        roundedSprite = Sprite.Create(
            roundedTexture,
            new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            new Vector4(16f, 16f, 16f, 16f)
        );
        roundedSprite.name = "Runtime rounded UI sprite";
        return roundedSprite;
    }

    private void ShowMainPage()
    {
        SwitchPage(mainPageGroup);
        RefreshWallet();
        if (previewApplier != null && skinCatalog != null)
            previewApplier.Apply(skinCatalog.GetSelectedOrFirstUnlocked());
    }

    private void ShowSkinsPage()
    {
        if (skinCatalog != null)
        {
            LepeshkaSkin selected = skinCatalog.GetSelectedOrFirstUnlocked();
            int selectedIndex = skinCatalog.IndexOf(selected);
            if (selectedIndex >= 0)
                skinIndex = selectedIndex;
        }

        SwitchPage(skinsPageGroup);
        RefreshSkinPage();
        SetFeedback(string.Empty);
    }

    private void ShowSettingsPage()
    {
        SwitchPage(settingsPageGroup);
        volumeSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        sensitivitySlider.SetValueWithoutNotify(GameSettings.MouseSensitivity);
        volumeValueText.text = Mathf.RoundToInt(GameSettings.MasterVolume * 100f) + "%";
        sensitivityValueText.text = GameSettings.MouseSensitivity.ToString("0.0");
        fullscreenButtonText.text = "Полный экран";
        Button fullButton = settingsPageGroup.transform.Find("Fullscreen toggle").GetComponent<Button>();
        fullButton.GetComponentInChildren<Text>().text = GameSettings.Fullscreen ? "ВКЛ." : "ВЫКЛ.";
        resolutionButtonText.text = GameSettings.GetCurrentResolutionLabel();
    }

    private void SwitchPage(CanvasGroup next)
    {
        if (next == null || next == currentPageGroup)
            return;

        if (pageTransition != null)
            StopCoroutine(pageTransition);

        pageTransition = StartCoroutine(TransitionPage(next));
    }

    private IEnumerator TransitionPage(CanvasGroup next)
    {
        CanvasGroup previous = currentPageGroup;
        next.gameObject.SetActive(true);
        next.alpha = 0f;
        next.interactable = false;
        next.blocksRaycasts = false;

        if (previous != null)
        {
            while (previous.alpha > 0.02f)
            {
                previous.alpha = Mathf.MoveTowards(previous.alpha, 0f, Time.unscaledDeltaTime * 5f);
                yield return null;
            }

            previous.alpha = 0f;
            previous.interactable = false;
            previous.blocksRaycasts = false;
            previous.gameObject.SetActive(false);
        }

        currentPageGroup = next;
        while (next.alpha < 0.98f)
        {
            next.alpha = Mathf.MoveTowards(next.alpha, 1f, Time.unscaledDeltaTime * 5f);
            yield return null;
        }

        next.alpha = 1f;
        next.interactable = true;
        next.blocksRaycasts = true;
        pageTransition = null;
    }

    private IEnumerator FadeCanvas(float targetAlpha, float duration, bool enableInputAtEnd)
    {
        float start = canvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(start, targetAlpha, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
        canvasGroup.interactable = enableInputAtEnd;
        canvasGroup.blocksRaycasts = true;
        rootFade = null;
    }

    private void ChangeSkin(int direction)
    {
        if (skinCatalog == null || skinCatalog.Skins.Count == 0)
            return;

        skinIndex = (skinIndex + direction + skinCatalog.Skins.Count) % skinCatalog.Skins.Count;
        RefreshSkinPage();
    }

    private void RefreshSkinPage()
    {
        if (skinCatalog == null || skinCatalog.Skins.Count == 0)
        {
            skinNameText.text = "Скины пока не добавлены";
            skinDescriptionText.text = "Создайте Lepeshka Skin и добавьте его в каталог в Inspector.";
            skinMetaText.text = string.Empty;
            skinStatusText.text = string.Empty;
            if (skinActionButton != null)
                skinActionButton.interactable = false;
            return;
        }

        skinIndex = Mathf.Clamp(skinIndex, 0, skinCatalog.Skins.Count - 1);
        LepeshkaSkin skin = skinCatalog.Skins[skinIndex];
        if (skin == null)
        {
            skinNameText.text = "Пустой слот";
            skinDescriptionText.text = "Добавьте скин в список Skin Catalog.";
            skinMetaText.text = string.Empty;
            skinStatusText.text = string.Empty;
            skinActionButton.interactable = false;
            return;
        }

        skinNameText.text = skin.DisplayName;
        skinDescriptionText.text = skin.Description;
        skinMetaText.text = skin.Rarity;
        walletText.text = "СЕМЕЧКИ  " + GameProgress.TotalCoins;

        if (previewApplier != null)
            previewApplier.Apply(skin);

        LepeshkaSkin selected = skinCatalog.GetSelectedOrFirstUnlocked();
        bool isSelected = selected == skin;
        if (!skin.IsUnlocked)
        {
            int remaining = Mathf.Max(0, skin.RequiredCoins - GameProgress.TotalCoins);
            skinStatusText.text = "ЗАБЛОКИРОВАНО  •  ЕЩЁ " + remaining + " СЕМЯН";
            skinStatusText.color = LockedRed;
            skinActionText.text = "НУЖНО " + skin.RequiredCoins + " СЕМЯН";
            skinActionButton.interactable = false;
        }
        else if (isSelected)
        {
            skinStatusText.text = "ЭТОТ СКИН УЖЕ ВЫБРАН";
            skinStatusText.color = CaramelBright;
            skinActionText.text = "ВЫБРАНО  ✓";
            skinActionButton.interactable = false;
        }
        else
        {
            skinStatusText.text = "ДОСТУПЕН";
            skinStatusText.color = Cream;
            skinActionText.text = "ВЫБРАТЬ СКИН";
            skinActionButton.interactable = true;
        }
    }

    private void SelectCurrentSkin()
    {
        if (skinCatalog == null || skinCatalog.Skins.Count == 0)
            return;

        LepeshkaSkin skin = skinCatalog.Skins[skinIndex];
        if (!skinCatalog.TrySelect(skin))
        {
            SetFeedback("Соберите больше семян, чтобы открыть этот скин.");
            return;
        }

        if (previewApplier != null)
            previewApplier.Apply(skin);

        RefreshSkinPage();
        SetFeedback("Скин сохранён и появится на лепёшке в игре.");
    }

    private void StartGame()
    {
        if (busy)
            return;

        if (!Application.CanStreamedLevelBeLoaded(gameplaySceneName))
        {
            SetFeedback("Игровая сцена не добавлена в список сцен сборки.");
            return;
        }

        busy = true;
        StartCoroutine(FadeAndLoadGame());
    }

    private IEnumerator FadeAndLoadGame()
    {
        canvasGroup.interactable = false;
        yield return FadeCanvas(0f, 0.35f, false);
        SceneManager.LoadScene(gameplaySceneName);
    }

    private void ExitGame()
    {
        if (busy)
            return;

        busy = true;
        StartCoroutine(FadeAndExit());
    }

    private IEnumerator FadeAndExit()
    {
        canvasGroup.interactable = false;
        yield return FadeCanvas(0f, 0.3f, false);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void ToggleFullscreen()
    {
        GameSettings.SetFullscreen(!GameSettings.Fullscreen);
        Button button = settingsPageGroup.transform.Find("Fullscreen toggle").GetComponent<Button>();
        button.GetComponentInChildren<Text>().text = GameSettings.Fullscreen ? "ВКЛ." : "ВЫКЛ.";
    }

    private void CycleResolution()
    {
        if (resolutionButtonText != null)
            resolutionButtonText.text = GameSettings.CycleResolution();
    }

    private void RefreshWallet()
    {
        if (walletText != null)
            walletText.text = "СЕМЕНА  " + GameProgress.TotalCoins;
    }

    private void HandleCoinsChanged(int total)
    {
        RefreshWallet();
        RefreshSkinPage();
    }

    private void SetFeedback(string message)
    {
        if (feedbackText != null)
            feedbackText.text = message;
    }
}
