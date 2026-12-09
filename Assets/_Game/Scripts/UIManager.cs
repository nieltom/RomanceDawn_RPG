using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Player HUD")]
    private GameObject hudContainer;
    private Image healthBarFill;
    private Text healthText;

    [Header("Quest Tracker")]
    private GameObject questContainer;
    private Text questTitleText;
    private Text questStatusText;
    private Text questDetailsText;

    [Header("Victory Screen")]
    private GameObject victoryPanel;

    [Header("Game Over Screen")]
    private GameObject gameOverPanel;

    private Player player;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        BuildUI();
        SubscribeEvents();
        UpdateQuestDisplay();
    }

    private void Update()
    {
        if (gameOverPanel != null && gameOverPanel.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                OnRespawnPressed();
            }
        }
    }

    private void SubscribeEvents()
    {
        player = FindAnyObjectByType<Player>();
        if (player != null)
        {
            player.OnHealthChanged += UpdateHealthBar;
            UpdateHealthBar(player.currentHealth, player.maxHealth);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnQuestStateChanged += UpdateQuestDisplay;
            GameManager.Instance.OnQuestProgressChanged += OnQuestProgressUpdated;
            GameManager.Instance.OnPlayerDied += ShowGameOver;
            GameManager.Instance.OnGameWon += ShowVictory;
        }
    }

    private void UpdateHealthBar(int current, int max)
    {
        if (healthBarFill != null && max > 0)
        {
            float pct = Mathf.Clamp01((float)current / max);
            healthBarFill.fillAmount = pct;
            healthBarFill.color = Color.Lerp(new Color(0.9f, 0.2f, 0.2f), new Color(0.2f, 0.85f, 0.3f), pct);
        }

        if (healthText != null)
        {
            healthText.text = $"HP: {current} / {max}";
        }
    }

    private void OnQuestProgressUpdated(int current, int total)
    {
        UpdateQuestDisplay();
    }

    private void UpdateQuestDisplay()
    {
        if (GameManager.Instance == null) return;

        QuestState state = GameManager.Instance.currentQuestState;
        int current = GameManager.Instance.skeletonsDefeated;
        int required = GameManager.Instance.skeletonsRequired;

        switch (state)
        {
            case QuestState.NotStarted:
                if (questStatusText != null) questStatusText.text = "Fale com o Prefeito Gordon";
                if (questDetailsText != null) questDetailsText.text = "A vila precisa de ajuda!";
                break;
            case QuestState.InProgress:
                if (questStatusText != null) questStatusText.text = $"Derrotar Esqueletos: {current} / {required}";
                if (questDetailsText != null) questDetailsText.text = "Explore a costa e expulse os piratas!";
                break;
            case QuestState.CanTurnIn:
                if (questStatusText != null) questStatusText.text = "Invasores Derrotados! (3/3)";
                if (questDetailsText != null) questDetailsText.text = "Retorne ao Prefeito Gordon!";
                break;
            case QuestState.Completed:
                if (questStatusText != null) questStatusText.text = "Vila dos Moinhos Salva!";
                if (questDetailsText != null) questDetailsText.text = "Missao concluida!";
                break;
        }
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void OnRespawnPressed()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RespawnPlayer();
        }
    }

    public void ShowVictory()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
    }

    public void CloseVictory()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
    }

    private Font GetDefaultFont()
    {
        Font f = Resources.Load<Font>("Fonts/GameFont");
        if (f != null) return f;
        f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (f == null)
        {
            Font[] fonts = Resources.FindObjectsOfTypeAll<Font>();
            if (fonts != null && fonts.Length > 0) f = fonts[0];
        }
        return f;
    }

    private void BuildUI()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("MainCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        if (FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        Font defaultFont = GetDefaultFont();

        // 1. Barra de Vida (canto superior esquerdo)
        hudContainer = new GameObject("PlayerHUD");
        hudContainer.transform.SetParent(canvas.transform, false);
        RectTransform hudRect = hudContainer.AddComponent<RectTransform>();
        hudRect.anchorMin = new Vector2(0f, 1f);
        hudRect.anchorMax = new Vector2(0f, 1f);
        hudRect.pivot = new Vector2(0f, 1f);
        hudRect.anchoredPosition = new Vector2(25, -25);
        hudRect.sizeDelta = new Vector2(280, 70);

        Image hudBg = hudContainer.AddComponent<Image>();
        hudBg.color = new Color(0.12f, 0.14f, 0.18f, 0.85f);

        // Nome do Jogador
        GameObject pNameObj = new GameObject("PlayerName");
        pNameObj.transform.SetParent(hudContainer.transform, false);
        RectTransform pnRect = pNameObj.AddComponent<RectTransform>();
        pnRect.anchorMin = new Vector2(0f, 1f);
        pnRect.anchorMax = new Vector2(1f, 1f);
        pnRect.pivot = new Vector2(0f, 1f);
        pnRect.anchoredPosition = new Vector2(12, -6);
        pnRect.sizeDelta = new Vector2(250, 22);

        Text pnText = pNameObj.AddComponent<Text>();
        pnText.font = defaultFont;
        pnText.fontSize = 16;
        pnText.fontStyle = FontStyle.Bold;
        pnText.color = new Color(1f, 0.9f, 0.4f);
        pnText.text = "Jogador";

        // Fundo da Barra
        GameObject barBg = new GameObject("HealthBarBG");
        barBg.transform.SetParent(hudContainer.transform, false);
        RectTransform bbgRect = barBg.AddComponent<RectTransform>();
        bbgRect.anchorMin = new Vector2(0f, 0f);
        bbgRect.anchorMax = new Vector2(1f, 0f);
        bbgRect.pivot = new Vector2(0f, 0f);
        bbgRect.anchoredPosition = new Vector2(12, 12);
        bbgRect.sizeDelta = new Vector2(-24, 22);

        Image barBgImg = barBg.AddComponent<Image>();
        barBgImg.color = new Color(0.25f, 0.1f, 0.1f, 1f);

        // Preenchimento da Barra
        GameObject barFill = new GameObject("HealthBarFill");
        barFill.transform.SetParent(barBg.transform, false);
        RectTransform bfillRect = barFill.AddComponent<RectTransform>();
        bfillRect.anchorMin = Vector2.zero;
        bfillRect.anchorMax = Vector2.one;
        bfillRect.sizeDelta = Vector2.zero;

        healthBarFill = barFill.AddComponent<Image>();
        healthBarFill.type = Image.Type.Filled;
        healthBarFill.fillMethod = Image.FillMethod.Horizontal;
        healthBarFill.fillAmount = 1f;
        healthBarFill.color = new Color(0.2f, 0.85f, 0.3f);

        // Texto de HP
        GameObject hTextObj = new GameObject("HealthText");
        hTextObj.transform.SetParent(barBg.transform, false);
        RectTransform htRect = hTextObj.AddComponent<RectTransform>();
        htRect.anchorMin = Vector2.zero;
        htRect.anchorMax = Vector2.one;
        htRect.sizeDelta = Vector2.zero;

        healthText = hTextObj.AddComponent<Text>();
        healthText.font = defaultFont;
        healthText.fontSize = 14;
        healthText.alignment = TextAnchor.MiddleCenter;
        healthText.fontStyle = FontStyle.Bold;
        healthText.color = Color.white;
        healthText.text = "HP: 100 / 100";

        // 2. Painel de Missao (canto superior direito)
        questContainer = new GameObject("QuestTracker");
        questContainer.transform.SetParent(canvas.transform, false);
        RectTransform questRect = questContainer.AddComponent<RectTransform>();
        questRect.anchorMin = new Vector2(1f, 1f);
        questRect.anchorMax = new Vector2(1f, 1f);
        questRect.pivot = new Vector2(1f, 1f);
        questRect.anchoredPosition = new Vector2(-25, -25);
        questRect.sizeDelta = new Vector2(300, 85);

        Image qBg = questContainer.AddComponent<Image>();
        qBg.color = new Color(0.12f, 0.14f, 0.18f, 0.85f);

        // Quest Title
        GameObject qTitleObj = new GameObject("Title");
        qTitleObj.transform.SetParent(questContainer.transform, false);
        RectTransform qtRect = qTitleObj.AddComponent<RectTransform>();
        qtRect.anchorMin = new Vector2(0f, 1f);
        qtRect.anchorMax = new Vector2(1f, 1f);
        qtRect.pivot = new Vector2(0f, 1f);
        qtRect.anchoredPosition = new Vector2(12, -8);
        qtRect.sizeDelta = new Vector2(-24, 20);

        questTitleText = qTitleObj.AddComponent<Text>();
        questTitleText.font = defaultFont;
        questTitleText.fontSize = 15;
        questTitleText.fontStyle = FontStyle.Bold;
        questTitleText.color = new Color(1f, 0.85f, 0.3f);
        questTitleText.text = "MISSÃO: ROMANCE DAWN";

        // Quest Status
        GameObject qStatusObj = new GameObject("Status");
        qStatusObj.transform.SetParent(questContainer.transform, false);
        RectTransform qsRect = qStatusObj.AddComponent<RectTransform>();
        qsRect.anchorMin = new Vector2(0f, 1f);
        qsRect.anchorMax = new Vector2(1f, 1f);
        qsRect.pivot = new Vector2(0f, 1f);
        qsRect.anchoredPosition = new Vector2(12, -30);
        qsRect.sizeDelta = new Vector2(-24, 22);

        questStatusText = qStatusObj.AddComponent<Text>();
        questStatusText.font = defaultFont;
        questStatusText.fontSize = 16;
        questStatusText.color = Color.white;
        questStatusText.text = "Fale com o Prefeito Gordon";

        // Quest Details
        GameObject qDetailsObj = new GameObject("Details");
        qDetailsObj.transform.SetParent(questContainer.transform, false);
        RectTransform qdRect = qDetailsObj.AddComponent<RectTransform>();
        qdRect.anchorMin = new Vector2(0f, 0f);
        qdRect.anchorMax = new Vector2(1f, 0f);
        qdRect.pivot = new Vector2(0f, 0f);
        qdRect.anchoredPosition = new Vector2(12, 8);
        qdRect.sizeDelta = new Vector2(-24, 20);

        questDetailsText = qDetailsObj.AddComponent<Text>();
        questDetailsText.font = defaultFont;
        questDetailsText.fontSize = 13;
        questDetailsText.fontStyle = FontStyle.Italic;
        questDetailsText.color = new Color(0.8f, 0.85f, 0.9f, 0.8f);
        questDetailsText.text = "A vila precisa de ajuda!";

        // 3. Dica de Controles (canto inferior esquerdo)
        GameObject hintObj = new GameObject("ControlsHint");
        hintObj.transform.SetParent(canvas.transform, false);
        RectTransform hRect = hintObj.AddComponent<RectTransform>();
        hRect.anchorMin = new Vector2(0f, 0f);
        hRect.anchorMax = new Vector2(0f, 0f);
        hRect.pivot = new Vector2(0f, 0f);
        hRect.anchoredPosition = new Vector2(25, 20);
        hRect.sizeDelta = new Vector2(480, 36);

        Image hintBg = hintObj.AddComponent<Image>();
        hintBg.color = new Color(0.08f, 0.1f, 0.12f, 0.75f);

        GameObject hintTextObj = new GameObject("HintText");
        hintTextObj.transform.SetParent(hintObj.transform, false);
        RectTransform htRect2 = hintTextObj.AddComponent<RectTransform>();
        htRect2.anchorMin = Vector2.zero;
        htRect2.anchorMax = Vector2.one;
        htRect2.offsetMin = new Vector2(10, 0);
        htRect2.offsetMax = new Vector2(-10, 0);

        Text hintText = hintTextObj.AddComponent<Text>();
        hintText.font = defaultFont;
        hintText.fontSize = 14;
        hintText.alignment = TextAnchor.MiddleLeft;
        hintText.color = new Color(0.9f, 0.9f, 0.9f, 0.9f);
        hintText.text = "[WASD] Mover  |  [ESPACO / Clique] Atacar  |  [E] Conversar";

        // 4. Tela de Game Over
        gameOverPanel = new GameObject("GameOverPanel");
        gameOverPanel.transform.SetParent(canvas.transform, false);
        RectTransform goRect = gameOverPanel.AddComponent<RectTransform>();
        goRect.anchorMin = Vector2.zero;
        goRect.anchorMax = Vector2.one;
        goRect.sizeDelta = Vector2.zero;

        Image goBg = gameOverPanel.AddComponent<Image>();
        goBg.color = new Color(0.2f, 0.05f, 0.05f, 0.85f);

        GameObject goTitleObj = new GameObject("GameOverTitle");
        goTitleObj.transform.SetParent(gameOverPanel.transform, false);
        RectTransform gotRect = goTitleObj.AddComponent<RectTransform>();
        gotRect.anchorMin = new Vector2(0.5f, 0.5f);
        gotRect.anchorMax = new Vector2(0.5f, 0.5f);
        gotRect.anchoredPosition = new Vector2(0, 30);
        gotRect.sizeDelta = new Vector2(600, 60);

        Text gotText = goTitleObj.AddComponent<Text>();
        gotText.font = defaultFont;
        gotText.fontSize = 42;
        gotText.alignment = TextAnchor.MiddleCenter;
        gotText.fontStyle = FontStyle.Bold;
        gotText.color = new Color(1f, 0.25f, 0.25f);
        gotText.text = "VOCÊ FOI DERROTADO!";

        GameObject goSubObj = new GameObject("GameOverSub");
        goSubObj.transform.SetParent(gameOverPanel.transform, false);
        RectTransform gosRect = goSubObj.AddComponent<RectTransform>();
        gosRect.anchorMin = new Vector2(0.5f, 0.5f);
        gosRect.anchorMax = new Vector2(0.5f, 0.5f);
        gosRect.anchoredPosition = new Vector2(0, -30);
        gosRect.sizeDelta = new Vector2(500, 40);

        Text gosText = goSubObj.AddComponent<Text>();
        gosText.font = defaultFont;
        gosText.fontSize = 22;
        gosText.alignment = TextAnchor.MiddleCenter;
        gosText.color = Color.white;
        gosText.text = "Pressione [R] para Renascer na Vila";

        gameOverPanel.SetActive(false);

        // 5. Tela de Vitoria
        victoryPanel = new GameObject("VictoryPanel");
        victoryPanel.transform.SetParent(canvas.transform, false);
        RectTransform vicRect = victoryPanel.AddComponent<RectTransform>();
        vicRect.anchorMin = Vector2.zero;
        vicRect.anchorMax = Vector2.one;
        vicRect.sizeDelta = Vector2.zero;

        Image vicBg = victoryPanel.AddComponent<Image>();
        vicBg.color = new Color(0.05f, 0.15f, 0.1f, 0.88f);

        GameObject vicBox = new GameObject("VictoryBox");
        vicBox.transform.SetParent(victoryPanel.transform, false);
        RectTransform vbRect = vicBox.AddComponent<RectTransform>();
        vbRect.anchorMin = new Vector2(0.5f, 0.5f);
        vbRect.anchorMax = new Vector2(0.5f, 0.5f);
        vbRect.sizeDelta = new Vector2(700, 320);

        Image vbBg = vicBox.AddComponent<Image>();
        vbBg.color = new Color(0.12f, 0.18f, 0.14f, 0.95f);

        // Titulo da Vitoria
        GameObject vtObj = new GameObject("VicTitle");
        vtObj.transform.SetParent(vicBox.transform, false);
        RectTransform vtRect = vtObj.AddComponent<RectTransform>();
        vtRect.anchorMin = new Vector2(0.5f, 1f);
        vtRect.anchorMax = new Vector2(0.5f, 1f);
        vtRect.anchoredPosition = new Vector2(0, -40);
        vtRect.sizeDelta = new Vector2(650, 50);

        Text vtText = vtObj.AddComponent<Text>();
        vtText.font = defaultFont;
        vtText.fontSize = 32;
        vtText.fontStyle = FontStyle.Bold;
        vtText.alignment = TextAnchor.MiddleCenter;
        vtText.color = new Color(1f, 0.85f, 0.3f);
        vtText.text = "Vila dos Moinhos Salva!";

        // Mensagem de Vitoria
        GameObject vsObj = new GameObject("VicStory");
        vsObj.transform.SetParent(vicBox.transform, false);
        RectTransform vstRect = vsObj.AddComponent<RectTransform>();
        vstRect.anchorMin = new Vector2(0.5f, 0.5f);
        vstRect.anchorMax = new Vector2(0.5f, 0.5f);
        vstRect.anchoredPosition = new Vector2(0, 5);
        vstRect.sizeDelta = new Vector2(600, 100);

        Text vsText = vsObj.AddComponent<Text>();
        vsText.font = defaultFont;
        vsText.fontSize = 18;
        vsText.alignment = TextAnchor.MiddleCenter;
        vsText.color = Color.white;
        vsText.lineSpacing = 1.2f;
        vsText.text = "Graças à sua bravura, a Vila dos Moinhos está a salvo!\nOs piratas esqueletos foram derrotados e a paz voltou à costa.\nSeu nome será lembrado como o início de uma grande lenda dos mares!";

        // Botao para continuar jogando
        GameObject vbObj = new GameObject("VicButton");
        vbObj.transform.SetParent(vicBox.transform, false);
        RectTransform vbtnRect = vbObj.AddComponent<RectTransform>();
        vbtnRect.anchorMin = new Vector2(0.5f, 0f);
        vbtnRect.anchorMax = new Vector2(0.5f, 0f);
        vbtnRect.anchoredPosition = new Vector2(0, 35);
        vbtnRect.sizeDelta = new Vector2(240, 45);

        Image vbtnImg = vbObj.AddComponent<Image>();
        vbtnImg.color = new Color(0.2f, 0.6f, 0.3f);

        Button vbtn = vbObj.AddComponent<Button>();
        vbtn.onClick.AddListener(CloseVictory);

        GameObject vbtnTextObj = new GameObject("Text");
        vbtnTextObj.transform.SetParent(vbObj.transform, false);
        RectTransform vbtRect = vbtnTextObj.AddComponent<RectTransform>();
        vbtRect.anchorMin = Vector2.zero;
        vbtRect.anchorMax = Vector2.one;
        vbtRect.sizeDelta = Vector2.zero;

        Text vbtText = vbtnTextObj.AddComponent<Text>();
        vbtText.font = defaultFont;
        vbtText.fontSize = 18;
        vbtText.fontStyle = FontStyle.Bold;
        vbtText.alignment = TextAnchor.MiddleCenter;
        vbtText.color = Color.white;
        vbtText.text = "Continuar Explorando";

        victoryPanel.SetActive(false);
    }
}
