using System;
using UnityEngine;

public enum QuestState
{
    NotStarted,
    InProgress,
    CanTurnIn,
    Completed
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Quest Configuration")]
    public QuestState currentQuestState = QuestState.NotStarted;
    public int skeletonsRequired = 3;
    public int skeletonsDefeated = 0;

    [Header("Player Tracking")]
    public Player player;
    public Vector2 playerSpawnPosition = new Vector2(0f, -3f);

    public event Action OnQuestStateChanged;
    public event Action<int, int> OnQuestProgressChanged;
    public event Action OnPlayerDied;
    public event Action OnGameWon;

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
        if (player == null)
        {
            player = FindAnyObjectByType<Player>();
        }
        if (player != null)
        {
            playerSpawnPosition = player.transform.position;
        }
    }

    public void StartQuest()
    {
        if (currentQuestState == QuestState.NotStarted)
        {
            currentQuestState = QuestState.InProgress;
            skeletonsDefeated = 0;
            OnQuestStateChanged?.Invoke();
            OnQuestProgressChanged?.Invoke(skeletonsDefeated, skeletonsRequired);
            
            if (player != null)
            {
                FloatingText.Spawn("Nova Missão: Salvar a Vila!", player.transform.position + Vector3.up, Color.yellow);
            }
        }
    }

    public void OnEnemyKilled(EnemyAI enemy)
    {
        if (currentQuestState == QuestState.InProgress)
        {
            skeletonsDefeated++;
            OnQuestProgressChanged?.Invoke(skeletonsDefeated, skeletonsRequired);

            if (skeletonsDefeated >= skeletonsRequired)
            {
                currentQuestState = QuestState.CanTurnIn;
                OnQuestStateChanged?.Invoke();

                if (player != null)
                {
                    FloatingText.Spawn("Missão Pronta! Retorne ao Prefeito!", player.transform.position + Vector3.up, Color.green);
                }
            }
        }
    }

    public void CompleteQuest()
    {
        if (currentQuestState == QuestState.CanTurnIn)
        {
            currentQuestState = QuestState.Completed;
            OnQuestStateChanged?.Invoke();
            OnGameWon?.Invoke();

            if (player != null)
            {
                FloatingText.Spawn("MISSÃO CONCLUÍDA!", player.transform.position + Vector3.up * 1.5f, Color.cyan);
            }
        }
    }

    public void TriggerPlayerDeath()
    {
        OnPlayerDied?.Invoke();
    }

    public void RespawnPlayer()
    {
        if (player != null)
        {
            player.Respawn(playerSpawnPosition);
        }
    }

    public void HealPlayer(int amount)
    {
        if (player != null)
        {
            player.Heal(amount);
        }
    }
}

