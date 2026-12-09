using System.Collections;
using UnityEngine;

public class NPC : MonoBehaviour
{
    [Header("NPC Identity")]
    public string npcName = "Prefeito Gordon";
    public string npcRole = "Chefe da Vila dos Moinhos";
    public Sprite portrait;

    [Header("Interaction Settings")]
    public float interactionDistance = 2.5f;
    public KeyCode interactKey = KeyCode.E;

    [Header("Dialogues per Quest State")]
    [TextArea(2, 4)]
    public string[] dialogueNotStarted;

    [TextArea(2, 4)]
    public string[] dialogueInProgress;

    [TextArea(2, 4)]
    public string[] dialogueCanTurnIn;

    [TextArea(2, 4)]
    public string[] dialogueCompleted;

    [Header("Special NPC Behavior")]
    public bool isQuestGiver = false;
    public bool isHealer = false;

    private Transform playerTransform;
    private bool playerInRange = false;
    private GameObject promptObj;

    private void Start()
    {
        CreatePromptIndicator();
        FindPlayer();
    }

    private void FindPlayer()
    {
        Player p = FindAnyObjectByType<Player>();
        if (p != null) playerTransform = p.transform;
    }

    private void Update()
    {
        if (playerTransform == null)
        {
            FindPlayer();
            if (playerTransform == null) return;
        }

        // Esconde o balão enquanto o diálogo estiver aberto na tela
        if (DialogueUI.Instance != null && DialogueUI.Instance.IsOpen)
        {
            if (promptObj != null && promptObj.activeSelf)
            {
                promptObj.SetActive(false);
            }
            return;
        }

        float dist = Vector2.Distance(transform.position, playerTransform.position);
        bool inRange = dist <= interactionDistance;

        if (inRange != playerInRange)
        {
            playerInRange = inRange;
            if (promptObj != null)
            {
                promptObj.SetActive(playerInRange);
            }
        }

        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            Interact();
        }
    }

    public void Interact()
    {
        if (DialogueUI.Instance == null || DialogueUI.Instance.IsOpen) return;

        string[] linesToSay = GetCurrentDialogueLines();
        if (linesToSay == null || linesToSay.Length == 0) return;

        DialogueUI.Instance.StartDialogue(npcName, npcRole, portrait, linesToSay, OnDialogueFinished);
    }

    private string[] GetCurrentDialogueLines()
    {
        QuestState state = GameManager.Instance != null ? GameManager.Instance.currentQuestState : QuestState.NotStarted;

        switch (state)
        {
            case QuestState.NotStarted:
                return dialogueNotStarted != null && dialogueNotStarted.Length > 0 ? dialogueNotStarted : dialogueInProgress;
            case QuestState.InProgress:
                return dialogueInProgress != null && dialogueInProgress.Length > 0 ? dialogueInProgress : dialogueNotStarted;
            case QuestState.CanTurnIn:
                return dialogueCanTurnIn != null && dialogueCanTurnIn.Length > 0 ? dialogueCanTurnIn : dialogueInProgress;
            case QuestState.Completed:
                return dialogueCompleted != null && dialogueCompleted.Length > 0 ? dialogueCompleted : dialogueCanTurnIn;
            default:
                return dialogueNotStarted;
        }
    }

    private void OnDialogueFinished()
    {
        if (GameManager.Instance == null) return;

        QuestState state = GameManager.Instance.currentQuestState;

        if (isQuestGiver)
        {
            if (state == QuestState.NotStarted)
            {
                GameManager.Instance.StartQuest();
            }
            else if (state == QuestState.CanTurnIn)
            {
                GameManager.Instance.CompleteQuest();
            }
        }

        if (isHealer)
        {
            GameManager.Instance.HealPlayer(100);
            FloatingText.Spawn("Vida Restaurada!", transform.position + Vector3.up * 1.5f, Color.green);
        }
    }

    private void CreatePromptIndicator()
    {
        promptObj = new GameObject("InteractPrompt");
        promptObj.transform.SetParent(transform);
        promptObj.transform.localPosition = new Vector3(0, 1.15f, 0);

        TextMesh tm = promptObj.AddComponent<TextMesh>();
        tm.text = "[E] Conversar";
        tm.fontSize = 22;
        tm.characterSize = 0.065f;
        tm.alignment = TextAlignment.Center;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.color = new Color(1f, 0.9f, 0.2f);

        MeshRenderer mr = promptObj.GetComponent<MeshRenderer>();
        if (mr != null) mr.sortingOrder = 100;

        promptObj.SetActive(false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}
