using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody))]
public sealed class LepeshkaLevelFlow : MonoBehaviour
{
    [Header("Падение и возврат")]
    [SerializeField] private float fallRespawnHeight = -8f;

    [Header("Завершение")]
    [SerializeField] private string menuSceneName = "MainMenu";

    [Header("Сообщения")]
    [SerializeField] private float messageDuration = 4f;

    private Rigidbody body;
    private ThirdPersonController controller;
    private AudioSource feedbackAudio;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private Vector3 checkpointPosition;
    private Quaternion checkpointRotation;
    private bool checkpointReached;
    private bool respawning;
    private bool levelComplete;
    private string currentMessage;
    private float messageUntil;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        if (GetComponent<CoinCollect>() == null)
        {
            gameObject.AddComponent<CoinCollect>();
        }
        if (GetComponent<LepeshkaExamLevelBuilder>() == null)
        {
            gameObject.AddComponent<LepeshkaExamLevelBuilder>();
        }
        controller = GetComponent<ThirdPersonController>();
        feedbackAudio = GetComponent<AudioSource>();
        if (feedbackAudio == null)
        {
            feedbackAudio = gameObject.AddComponent<AudioSource>();
        }
        feedbackAudio.playOnAwake = false;
        feedbackAudio.spatialBlend = 0f;
        feedbackAudio.volume = 0.35f;
    }

    private void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        checkpointPosition = startPosition;
        checkpointRotation = startRotation;
        ShowStatusMessage("Экзамен начат. Комиссия ведёт протокол.", 3.5f);
    }

    private void Update()
    {
        if (!levelComplete && !respawning && transform.position.y < fallRespawnHeight)
        {
            BeginRespawn("Гравитация зафиксировала нарушение. Возврат к последней печати.");
        }
    }

    public bool SetCheckpoint(Transform marker)
    {
        if (levelComplete || marker == null)
        {
            return false;
        }

        checkpointPosition = marker.position;
        checkpointRotation = Quaternion.Euler(0f, marker.eulerAngles.y, 0f);
        checkpointReached = true;
        ShowStatusMessage("УСЛОВНО ДОПУЩЕНО\nКонтрольная печать сохранена.");
        LepeshkaProceduralAudio.PlayTone(feedbackAudio, 460, 0.22f, 0.45f);
        return true;
    }

    public void NotifySeedCollected()
    {
        if (levelComplete)
        {
            return;
        }

        ShowStatusMessage($"Семечко принято. Всего собрано: {GameProgress.TotalCoins}.", 2.2f);
        LepeshkaProceduralAudio.PlayTone(feedbackAudio, 920, 0.11f, 0.3f);
    }

    public void ShowStatusMessage(string message, float duration = -1f)
    {
        if (string.IsNullOrWhiteSpace(message) || levelComplete)
        {
            return;
        }

        currentMessage = message;
        messageUntil = Time.unscaledTime + (duration > 0f ? duration : messageDuration);
    }

    public void RespawnFromObstacle()
    {
        BeginRespawn("Столкновение оформлено актом № 404. Повторный замер — с последней печати.");
    }

    public void RespawnFromBurner()
    {
        BeginRespawn("Лепёшка сгорела. Пересдача — с последней контрольной печати.");
    }

    public void RespawnFromFall()
    {
        BeginRespawn("Вы покинули площадку. Повторная попытка — без штрафа за семечки.");
    }

    public void CompleteLevel()
    {
        if (levelComplete || respawning)
        {
            return;
        }

        levelComplete = true;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.isKinematic = true;
        if (controller != null)
        {
            controller.enabled = false;
        }

        currentMessage = "КРУГЛОСТЬ ПОДТВЕРЖДЕНА\nЖалоба принята в двух экземплярах.";
        messageUntil = float.PositiveInfinity;
        LepeshkaProceduralAudio.PlayTone(feedbackAudio, 660, 0.38f, 0.5f);
    }

    private void BeginRespawn(string message)
    {
        if (levelComplete || respawning)
        {
            return;
        }

        StartCoroutine(RespawnAfterPhysicsStep(message));
    }

    private IEnumerator RespawnAfterPhysicsStep(string message)
    {
        respawning = true;
        if (controller != null)
        {
            controller.enabled = false;
        }

        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        yield return new WaitForFixedUpdate();

        Vector3 targetPosition = checkpointReached ? checkpointPosition : startPosition;
        Quaternion targetRotation = checkpointReached ? checkpointRotation : startRotation;
        LepeshkaHeatState heatState = GetComponent<LepeshkaHeatState>();
        if (heatState != null)
        {
            heatState.ResetAppearance();
        }

        transform.SetPositionAndRotation(targetPosition, targetRotation);
        body.position = targetPosition;
        body.rotation = targetRotation;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        Physics.SyncTransforms();

        if (controller != null)
        {
            controller.ResetAfterRespawn(targetPosition, targetRotation);
            controller.enabled = true;
        }

        body.WakeUp();
        respawning = false;
        ShowStatusMessage(message);
    }

    private void OnGUI()
    {
        DrawSeedCounter();
        if (string.IsNullOrEmpty(currentMessage) || Time.unscaledTime > messageUntil)
        {
            return;
        }

        float width = Mathf.Min(680f, Screen.width - 24f);
        bool showButtons = levelComplete;
        float height = showButtons ? 154f : 96f;
        // On narrow Game Views, keep the message below the seed counter instead
        // of letting both HUD elements occupy the same top-right area.
        float panelY = Screen.width < 900f ? 72f : 18f;
        Rect panel = new Rect((Screen.width - width) * 0.5f, panelY, width, height);
        Color previousColor = GUI.color;

        GUI.color = new Color(0.16f, 0.09f, 0.035f, 0.95f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = Color.white;

        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold,
            fontSize = Mathf.Clamp(Screen.height / 36, 16, 25),
            wordWrap = true,
            padding = new RectOffset(16, 16, 7, 7)
        };
        Rect messageRect = showButtons
            ? new Rect(panel.x + 12f, panel.y + 6f, panel.width - 24f, 74f)
            : panel;
        GUI.Label(messageRect, currentMessage, style);

        if (showButtons)
        {
            float buttonWidth = (width - 54f) * 0.5f;
            Rect retry = new Rect(panel.x + 18f, panel.y + 94f, buttonWidth, 42f);
            Rect menu = new Rect(retry.xMax + 18f, retry.y, buttonWidth, 42f);
            if (GUI.Button(retry, "Пересдать экзамен"))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            if (GUI.Button(menu, "В меню комиссии"))
            {
                SceneManager.LoadScene(menuSceneName);
            }
        }

        GUI.color = previousColor;
    }

    private void DrawSeedCounter()
    {
        const float width = 210f;
        const float height = 46f;
        Rect counter = new Rect(Screen.width - width - 18f, 18f, width, height);
        Color previousColor = GUI.color;
        GUI.color = new Color(0.16f, 0.09f, 0.035f, 0.88f);
        GUI.Box(counter, GUIContent.none);
        GUI.color = Color.white;
        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold,
            fontSize = Mathf.Clamp(Screen.height / 42, 14, 20)
        };
        GUI.Label(counter, $"СЕМЕЧКИ: {GameProgress.TotalCoins}", style);
        GUI.color = previousColor;
    }
}
