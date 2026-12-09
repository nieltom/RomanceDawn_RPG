using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public class DemoInitializer : MonoBehaviour
{
    // Reseta a flag estatica ao entrar no Play Mode
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { initialized = false; }

    private static bool initialized = false;

    private const float ENEMY_SCALE = 1.0f;
    private const float NPC_SCALE   = 1.0f;

    private void Awake()
    {
        if (initialized) return;
        initialized = true;

        // Evita inicializar em cenas vazias sem Player
        if (FindAnyObjectByType<Player>() == null)
        {
            Debug.LogWarning("Nenhum Player encontrado na cena atual.");
            return;
        }

        RunSetup();
    }

    [ContextMenu("Criar NPCs e Inimigos na Cena")]
    public void SetupInEditor()
    {
        RunSetup();

#if UNITY_EDITOR
        EditorUtility.SetDirty(gameObject);
        EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
    }

    private void RunSetup()
    {
        EnsureCoreSystems();
        ConfigurePlayer();
        ConfigureNPC1();
        EnsureAdditionalNPCs();
        EnsureEnemies();
    }

    private void EnsureCoreSystems()
    {
        if (GameManager.Instance == null)
            new GameObject("GameManager").AddComponent<GameManager>();
        if (DialogueUI.Instance == null)
            new GameObject("DialogueUI").AddComponent<DialogueUI>();
        if (UIManager.Instance == null)
            new GameObject("UIManager").AddComponent<UIManager>();
    }

    private void ConfigurePlayer()
    {
        Player player = FindAnyObjectByType<Player>();
        if (player == null) return;

        if (player.GetComponent<PlayerCombat>() == null)
        {
            player.gameObject.AddComponent<PlayerCombat>();
        }

        if (GameManager.Instance != null && GameManager.Instance.player == null)
        {
            GameManager.Instance.player = player;
            GameManager.Instance.playerSpawnPosition = player.transform.position;
        }
    }

    private void ConfigureNPC1()
    {
        GameObject npc1 = GameObject.Find("NPC_1");
        if (npc1 == null) return;

        NPC npcComp = npc1.GetComponent<NPC>() ?? npc1.AddComponent<NPC>();

        npcComp.npcName = "Prefeito Gordon";
        npcComp.npcRole = "Líder da Vila dos Moinhos";
        npcComp.isQuestGiver = true;
        npcComp.interactionDistance = 2.5f;

        Sprite portrait = Resources.Load<Sprite>("UI/NPC");
        if (portrait != null) npcComp.portrait = portrait;

        npcComp.dialogueNotStarted = new string[]
        {
            "Olá, jovem aventureiro! Que alívio ver alguém corajoso por aqui!",
            "A Ilha dos Moinhos foi invadida por dezenas de Piratas Esqueletos espalhados por todo o território!",
            "Eles desembarcaram pela costa norte e pelas planícies do sul saqueando nossas terras.",
            "Fale com a Guarda Lyra na saída norte e com o Ferreiro Goran a leste para se equipar.",
            "Expulse os invasores! Derrote pelo menos 3 Piratas Esqueletos pelo mapa para salvar nossa vila!"
        };
        npcComp.dialogueInProgress = new string[]
        {
            "Os piratas esqueletos ainda estão infestando os arredores da ilha!",
            "Eles patrulham os campos abertos ao norte, sul, leste e oeste.",
            "Derrote pelo menos 3 invasores para começar a restaurar a paz na ilha!"
        };
        npcComp.dialogueCanTurnIn = new string[]
        {
            "Pelos deuses dos mares! Você enfrentou e derrotou os piratas!",
            "Toda a população da Vila dos Moinhos comemora a sua bravura!",
            "Este é o início da sua grande lenda como guerreiro dos mares!"
        };
        npcComp.dialogueCompleted = new string[]
        {
            "A vila está segura graças a você!",
            "Sinta-se à vontade para explorar toda a extensão da ilha e caçar o restante dos piratas!"
        };

        if (npc1.GetComponent<Collider2D>() == null)
        {
            var col = npc1.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;
            col.isTrigger = false;
        }
    }

    // NPCs secundarios da vila
    private void EnsureAdditionalNPCs()
    {
        Sprite body      = GetSpriteFromStrip("Sprites/NPC/base_idle_strip9", 0);
        Sprite spikey    = GetSpriteFromStrip("Sprites/NPC/spikeyhair_idle_strip9", 0);
        Sprite curly     = GetSpriteFromStrip("Sprites/NPC/curlyhair_idle_strip9", 0);
        Sprite mop       = GetSpriteFromStrip("Sprites/NPC/mophair_idle_strip9", 0);
        Sprite portrait  = Resources.Load<Sprite>("UI/NPC");

        // ---- Guarda Lyra ----
        if (GameObject.Find("NPC_GuardaLyra") == null)
        {
            var go = CreateNPCVisual("NPC_GuardaLyra", new Vector3(-1.8f, 2.0f, 0f), body, spikey, new Color(0.2f, 0.5f, 0.9f));
            var npc = go.AddComponent<NPC>();
            npc.npcName = "Guarda Lyra"; npc.npcRole = "Defensora da Vila";
            npc.portrait = portrait; npc.isHealer = true; npc.interactionDistance = 2.5f;
            npc.dialogueNotStarted = new string[]
            {
                "Atencao, recruta! A passagem norte esta perigosa!",
                "Pressione [ESPACO] ou [clique esquerdo] para golpear com sua espada!",
                "Se voce estiver ferido, converse comigo para eu restaurar sua vida gratuitamente!",
                "Fale primeiro com o Prefeito Gordon se ainda nao aceitou a missao."
            };
            npc.dialogueInProgress = new string[]
            {
                "Mantenha a guarda alta! Golpeie antes que eles alcancem voce.",
                "Percebi que voce estava em combate. Deixe-me cuidar das suas feridas! (Vida Restaurada!)"
            };
            npc.dialogueCanTurnIn = new string[]
            {
                "Excelente trabalho! Os esqueletos estao recuando.",
                "Va ate o Prefeito Gordon para relatar sua vitoria!"
            };
            npc.dialogueCompleted = new string[] { "Com defensores como voce, nossa vila nunca caira!" };
        }

        // ---- Ferreiro Goran ----
        if (GameObject.Find("NPC_FerreiroGoran") == null)
        {
            var go = CreateNPCVisual("NPC_FerreiroGoran", new Vector3(3.5f, -2.5f, 0f), body, curly, new Color(0.85f, 0.45f, 0.1f));
            var npc = go.AddComponent<NPC>();
            npc.npcName = "Ferreiro Goran"; npc.npcRole = "Mestre da Forja";
            npc.portrait = portrait; npc.interactionDistance = 2.5f;
            npc.dialogueNotStarted = new string[]
            {
                "Hahaha! O que traz voce a minha oficina, jovem?",
                "Minha forja prepara o melhor aco da regiao. Basta timing e coragem!",
                "Va falar com o Prefeito Gordon na praca para ajudar na defesa da ilha."
            };
            npc.dialogueInProgress = new string[]
            {
                "Sinta o peso da sua lamina! Nao hesite ao atacar.",
                "Eles usam espadas lentas, entao ataque com [ESPACO] assim que se aproximarem e recue!",
                "Quebre a espinha desses piratas por nos!"
            };
            npc.dialogueCanTurnIn = new string[]
            {
                "Um verdadeiro espadachim dos mares! Vi a poeira subir de longe com seus golpes.",
                "O Prefeito esta esperando por voce para comemorar!"
            };
            npc.dialogueCompleted = new string[] { "Essa espada serviu muito bem em suas maos. Nunca se esqueca da disciplina da forja!" };
        }

        // ---- Maya ----
        if (GameObject.Find("NPC_Maya") == null)
        {
            var go = CreateNPCVisual("NPC_Maya", new Vector3(2.5f, 1.0f, 0f), body, mop, new Color(0.95f, 0.85f, 0.3f));
            var npc = go.AddComponent<NPC>();
            npc.npcName = "Maya"; npc.npcRole = "Moradora da Ilha";
            npc.portrait = portrait; npc.interactionDistance = 2.5f;
            npc.dialogueNotStarted = new string[]
            {
                "Socorro! Eu vi aquelas criaturas assustadoras surgindo da costa!",
                "Estou com tanto medo... Por favor, fale com o Prefeito Gordon para nos salvar!"
            };
            npc.dialogueInProgress = new string[]
            {
                "Cuidado ao redor dos arbustos a oeste! Os esqueletos emboscam viajantes por ali.",
                "Estamos todos torcendo para que voce consiga derrota-los!"
            };
            npc.dialogueCanTurnIn = new string[]
            {
                "Voce conseguiu?! Os invasores foram derrotados!",
                "Muito obrigada! Voce e o heroi da Vila dos Moinhos!"
            };
            npc.dialogueCompleted = new string[] { "Agora posso passear pela costa em paz. Obrigada por tudo!" };
        }
    }

    // Inimigos iniciais
    private void EnsureEnemies()
    {
        if (GameObject.Find("Inimigos_Mapa") != null || FindAnyObjectByType<EnemyAI>() != null)
        {
            return;
        }

        CreateSkeletonEnemy("Pirata_Esqueleto_1", new Vector3(-7.5f,  2.5f, 0f), 40, 15, 2.0f);
        CreateSkeletonEnemy("Pirata_Esqueleto_2", new Vector3( 7.5f,  2.0f, 0f), 40, 15, 2.2f);
        CreateSkeletonEnemy("Pirata_Esqueleto_3", new Vector3(-6.5f, -1.0f, 0f), 40, 15, 2.1f);
        CreateSkeletonEnemy("Capitao_Esqueleto",  new Vector3( 0.0f,  5.0f, 0f), 65, 20, 2.4f, true);
    }

    private GameObject CreateNPCVisual(string goName, Vector3 position, Sprite body, Sprite hair, Color hairColor)
    {
        GameObject root = new GameObject(goName);
        root.transform.position = position;
        root.transform.localScale = Vector3.one * NPC_SCALE;

        // Corpo
        var bodyObj = new GameObject("body");
        bodyObj.transform.SetParent(root.transform, false);
        var bsr = bodyObj.AddComponent<SpriteRenderer>();
        bsr.sprite = body != null ? body : CreateFallbackSprite(new Color(0.3f, 0.6f, 0.85f));
        bsr.sortingOrder = 10;

        // Cabelo
        if (hair != null)
        {
            var hairObj = new GameObject("hair");
            hairObj.transform.SetParent(root.transform, false);
            var hsr = hairObj.AddComponent<SpriteRenderer>();
            hsr.sprite = hair;
            hsr.color = hairColor;
            hsr.sortingOrder = 11;
        }

        var col = root.AddComponent<CircleCollider2D>();
        col.radius = 0.45f;

        return root;
    }

    private GameObject CreateSkeletonEnemy(string goName, Vector3 position, int hp, int dmg, float speed, bool isBoss = false)
    {
        GameObject skel = new GameObject(goName);
        skel.transform.position = position;
        skel.transform.localScale = Vector3.one * ENEMY_SCALE * (isBoss ? 1.3f : 1.0f);

        var sr = skel.AddComponent<SpriteRenderer>();
        var idleFirst = GetSpriteFromStrip("Sprites/Skeleton/skeleton_idle_strip6", 0);
        sr.sprite = idleFirst != null ? idleFirst : CreateFallbackSprite(new Color(0.9f, 0.9f, 0.9f));
        sr.sortingOrder = 10;
        if (isBoss) sr.color = new Color(1f, 0.85f, 0.7f);

        var rb = skel.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.linearDamping = 5f;

        var col = skel.AddComponent<CircleCollider2D>();
        col.radius = 0.4f;
        col.offset = new Vector2(0f, -0.1f);

        var ai = skel.AddComponent<EnemyAI>();
        ai.enemyName       = isBoss ? "Capitao Esqueleto Barbafria" : "Pirata Esqueleto";
        ai.maxHealth       = hp;
        ai.currentHealth   = hp;
        ai.attackDamage    = dmg;
        ai.moveSpeed       = speed;
        ai.detectionRadius = isBoss ? 6.5f : 5.0f;
        ai.attackRange     = isBoss ? 1.4f : 1.1f;

        return skel;
    }

    private Sprite GetSpriteFromStrip(string resourcePath, int index)
    {
        var sprites = Resources.LoadAll<Sprite>(resourcePath);
        if (sprites != null && sprites.Length > index) return sprites[index];
        return null;
    }

    private Sprite CreateFallbackSprite(Color color)
    {
        var tex = new Texture2D(16, 16);
        var cols = new Color[256];
        for (int i = 0; i < cols.Length; i++) cols[i] = color;
        tex.SetPixels(cols);
        tex.filterMode = FilterMode.Point;
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
    }
}
