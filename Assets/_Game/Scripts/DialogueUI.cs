using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }

    [Header("UI Elements")]
    public GameObject dialogueBox;
    public Image portraitImage;
    public Text nameText;
    public Text roleText;
    public Text messageText;
    public Text promptText;

    public bool IsOpen => dialogueBox != null && dialogueBox.activeSelf;

    private string[] currentLines;
    private int currentLineIndex = 0;
    private bool isTyping = false;
    private Action onDialogueCompleted;
    private Coroutine typingCoroutine;
    private Player cachedPlayer;
    private float nextAllowedInputTime = 0f;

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
        if (dialogueBox == null)
        {
            BuildDialogueUI();
        }
        if (dialogueBox != null)
        {
            dialogueBox.SetActive(false);
        }
    }

    private void Update()
    {
        if (!IsOpen) return;

        // Evita avançar ou fechar no mesmo frame em que o diálogo foi aberto
        if (Time.time < nextAllowedInputTime) return;

        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            AdvanceDialogue();
        }
    }

    public void StartDialogue(string speakerName, string speakerRole, Sprite portrait, string[] lines, Action onComplete)
    {
        if (lines == null || lines.Length == 0) return;

        if (dialogueBox == null)
        {
            BuildDialogueUI();
        }

        // Delay de segurança para não consumir a mesma tecla que abriu o diálogo
        nextAllowedInputTime = Time.time + 0.3f;

        currentLines = lines;
        currentLineIndex = 0;
        onDialogueCompleted = onComplete;

        if (nameText != null) nameText.text = speakerName;
        if (roleText != null) roleText.text = string.IsNullOrEmpty(speakerRole) ? "" : $"- {speakerRole}";

        if (portraitImage != null)
        {
            Sprite chosenPortrait = portrait != null ? portrait : Resources.Load<Sprite>("UI/NPC");
            if (chosenPortrait != null)
            {
                portraitImage.sprite = chosenPortrait;
                portraitImage.gameObject.SetActive(true);
            }
            else
            {
                portraitImage.gameObject.SetActive(false);
            }
        }

        if (cachedPlayer == null)
        {
            cachedPlayer = FindAnyObjectByType<Player>();
        }
        if (cachedPlayer != null)
        {
            cachedPlayer.canMove = false;
        }

        dialogueBox.SetActive(true);
        dialogueBox.transform.SetAsLastSibling(); // Garante que fica na frente de todos os elementos de UI

        DisplayCurrentLine();
    }

    private void DisplayCurrentLine()
    {
        if (currentLines != null && currentLineIndex < currentLines.Length)
        {
            if (typingCoroutine != null) StopCoroutine(typingCoroutine);
            typingCoroutine = StartCoroutine(TypeLineRoutine(currentLines[currentLineIndex]));
        }
        else
        {
            CloseDialogue();
        }
    }

    private IEnumerator TypeLineRoutine(string line)
    {
        isTyping = true;
        if (messageText != null) messageText.text = "";
        if (promptText != null) promptText.text = "";

        char[] chars = line.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (messageText != null) messageText.text += chars[i];
            yield return new WaitForSeconds(0.015f);
        }

        isTyping = false;
        if (promptText != null) promptText.text = "[E] Continuar";
    }

    private void AdvanceDialogue()
    {
        nextAllowedInputTime = Time.time + 0.15f;

        if (isTyping)
        {
            // Se ainda estava digitando, completa a linha inteira instantaneamente
            if (typingCoroutine != null) StopCoroutine(typingCoroutine);
            if (messageText != null && currentLines != null && currentLineIndex < currentLines.Length)
            {
                messageText.text = currentLines[currentLineIndex];
            }
            isTyping = false;
            if (promptText != null) promptText.text = "[E] Continuar";
        }
        else
        {
            currentLineIndex++;
            DisplayCurrentLine();
        }
    }

    public void CloseDialogue()
    {
        if (dialogueBox != null)
        {
            dialogueBox.SetActive(false);
        }

        if (cachedPlayer != null)
        {
            cachedPlayer.canMove = true;
        }

        onDialogueCompleted?.Invoke();
    }

    private Font GetDefaultFont()
    {
        // 1. Tenta a fonte adicionada explicitamente
        Font f = Resources.Load<Font>("Fonts/GameFont");
        if (f != null) return f;

        // 2. Tenta fontes do sistema
        f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (f == null)
        {
            Font[] fonts = Resources.FindObjectsOfTypeAll<Font>();
            if (fonts != null && fonts.Length > 0) f = fonts[0];
        }
        return f;
    }

    private void BuildDialogueUI()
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

        // Painel principal da caixa de dialogo
        dialogueBox = new GameObject("DialogueBox");
        dialogueBox.transform.SetParent(canvas.transform, false);

        RectTransform boxRect = dialogueBox.AddComponent<RectTransform>();
        boxRect.anchorMin = new Vector2(0.5f, 0f);
        boxRect.anchorMax = new Vector2(0.5f, 0f);
        boxRect.pivot = new Vector2(0.5f, 0f);
        boxRect.anchoredPosition = new Vector2(0, 35);
        boxRect.sizeDelta = new Vector2(920, 210);

        // Moldura / Fundo do diálogo
        Image bgImage = dialogueBox.AddComponent<Image>();
        Sprite hudSprite = Resources.Load<Sprite>("UI/hud_dialogue");
        if (hudSprite != null)
        {
            bgImage.sprite = hudSprite;
            bgImage.type = Image.Type.Sliced;
            bgImage.color = Color.white;
        }
        else
        {
            bgImage.color = new Color(0.08f, 0.1f, 0.14f, 0.95f);
        }

        // Fundo do Portrait
        GameObject portBgObj = new GameObject("PortraitBG");
        portBgObj.transform.SetParent(dialogueBox.transform, false);
        RectTransform portBgRect = portBgObj.AddComponent<RectTransform>();
        portBgRect.anchorMin = new Vector2(0f, 0.5f);
        portBgRect.anchorMax = new Vector2(0f, 0.5f);
        portBgRect.pivot = new Vector2(0.5f, 0.5f);
        portBgRect.anchoredPosition = new Vector2(95, 0);
        portBgRect.sizeDelta = new Vector2(136, 136);

        Image portBgImg = portBgObj.AddComponent<Image>();
        portBgImg.color = new Color(0.15f, 0.18f, 0.22f, 0.9f);

        // Foto do personagem
        GameObject portraitObj = new GameObject("Portrait");
        portraitObj.transform.SetParent(portBgObj.transform, false);
        RectTransform portRect = portraitObj.AddComponent<RectTransform>();
        portRect.anchorMin = Vector2.zero;
        portRect.anchorMax = Vector2.one;
        portRect.sizeDelta = new Vector2(-8, -8);

        portraitImage = portraitObj.AddComponent<Image>();
        portraitImage.preserveAspect = true;

        // Container de Texto
        GameObject textContainer = new GameObject("TextContainer");
        textContainer.transform.SetParent(dialogueBox.transform, false);
        RectTransform tcRect = textContainer.AddComponent<RectTransform>();
        tcRect.anchorMin = new Vector2(0f, 0f);
        tcRect.anchorMax = new Vector2(1f, 1f);
        tcRect.offsetMin = new Vector2(185, 22);
        tcRect.offsetMax = new Vector2(-35, -20);

        // Header do Nome e Cargo
        GameObject headerObj = new GameObject("Header");
        headerObj.transform.SetParent(textContainer.transform, false);
        RectTransform headerRect = headerObj.AddComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0f, 1f);
        headerRect.anchorMax = new Vector2(1f, 1f);
        headerRect.pivot = new Vector2(0f, 1f);
        headerRect.anchoredPosition = Vector2.zero;
        headerRect.sizeDelta = new Vector2(0, 34);

        // Nome do Falante
        GameObject nameObj = new GameObject("NameText");
        nameObj.transform.SetParent(headerObj.transform, false);
        RectTransform nameRect = nameObj.AddComponent<RectTransform>();
        nameRect.anchorMin = new Vector2(0f, 0f);
        nameRect.anchorMax = new Vector2(0.5f, 1f);
        nameRect.pivot = new Vector2(0f, 0.5f);
        nameRect.sizeDelta = Vector2.zero;

        nameText = nameObj.AddComponent<Text>();
        nameText.font = defaultFont;
        nameText.fontSize = 24;
        nameText.fontStyle = FontStyle.Bold;
        nameText.alignment = TextAnchor.MiddleLeft;
        nameText.color = new Color(1f, 0.88f, 0.35f);

        // Cargo do Falante
        GameObject roleObj = new GameObject("RoleText");
        roleObj.transform.SetParent(headerObj.transform, false);
        RectTransform roleRect = roleObj.AddComponent<RectTransform>();
        roleRect.anchorMin = new Vector2(0.5f, 0f);
        roleRect.anchorMax = new Vector2(1f, 1f);
        roleRect.pivot = new Vector2(0f, 0.5f);
        roleRect.sizeDelta = Vector2.zero;

        roleText = roleObj.AddComponent<Text>();
        roleText.font = defaultFont;
        roleText.fontSize = 18;
        roleText.fontStyle = FontStyle.Italic;
        roleText.alignment = TextAnchor.MiddleLeft;
        roleText.color = new Color(0.75f, 0.85f, 0.95f, 0.85f);

        // Texto da Mensagem
        GameObject msgObj = new GameObject("MessageText");
        msgObj.transform.SetParent(textContainer.transform, false);
        RectTransform msgRect = msgObj.AddComponent<RectTransform>();
        msgRect.anchorMin = new Vector2(0f, 0f);
        msgRect.anchorMax = new Vector2(1f, 1f);
        msgRect.offsetMin = new Vector2(0, 26);
        msgRect.offsetMax = new Vector2(0, -38);

        messageText = msgObj.AddComponent<Text>();
        messageText.font = defaultFont;
        messageText.fontSize = 21;
        messageText.color = Color.white;
        messageText.lineSpacing = 1.2f;

        // Prompt para Continuar ([E] Continuar)
        GameObject promptGO = new GameObject("PromptText");
        promptGO.transform.SetParent(textContainer.transform, false);
        RectTransform promptRect = promptGO.AddComponent<RectTransform>();
        promptRect.anchorMin = new Vector2(1f, 0f);
        promptRect.anchorMax = new Vector2(1f, 0f);
        promptRect.pivot = new Vector2(1f, 0f);
        promptRect.anchoredPosition = new Vector2(0, 0);
        promptRect.sizeDelta = new Vector2(220, 26);

        promptText = promptGO.AddComponent<Text>();
        promptText.font = defaultFont;
        promptText.fontSize = 17;
        promptText.fontStyle = FontStyle.Bold;
        promptText.alignment = TextAnchor.MiddleRight;
        promptText.color = new Color(1f, 0.85f, 0.25f);
    }
}
