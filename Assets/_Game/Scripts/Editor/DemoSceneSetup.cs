using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public static class DemoSceneSetup
{
    private const string MainScenePath = "Assets/Scenes/SampleScene.unity";

    static DemoSceneSetup()
    {
        EditorApplication.delayCall += CheckAndSetupScene;
    }

    [MenuItem("Ferramentas/Configurar NPCs e Inimigos na Cena")]
    public static void ManualSetup()
    {
        EnsureSampleSceneOpen();
        PopulateScene(true);
    }

    [MenuItem("Ferramentas/Regenerar Inimigos no Mapa")]
    public static void CleanAndRegenerate()
    {
        EnsureSampleSceneOpen();
        RemoveOldEnemiesAndDecor();
        PopulateScene(true);
    }

    private static bool EnsureSampleSceneOpen()
    {
        if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return false;

        var activeScene = EditorSceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(activeScene.path) && File.Exists(MainScenePath))
        {
            // Se o Unity abriu uma cena "Untitled" vazia em vez da SampleScene, abre a SampleScene automaticamente
            bool hasPlayerOrGrid = GameObject.Find("Grid") != null || Object.FindAnyObjectByType<Player>() != null;
            if (!hasPlayerOrGrid)
            {
                EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
                return true;
            }
        }
        return activeScene.name == "SampleScene";
    }

    private static void RemoveOldEnemiesAndDecor()
    {
        GameObject cenario = GameObject.Find("Cenario_Vila");
        if (cenario != null)
        {
            Undo.DestroyObjectImmediate(cenario);
        }

        GameObject oldInimigos = GameObject.Find("Inimigos_Mapa");
        if (oldInimigos != null)
        {
            Undo.DestroyObjectImmediate(oldInimigos);
        }

        string[] oldNames = new string[] { "Pirata_Esqueleto_1", "Pirata_Esqueleto_2", "Pirata_Esqueleto_3", "Capitao_Esqueleto" };
        foreach (string n in oldNames)
        {
            GameObject obj = GameObject.Find(n);
            if (obj != null) Undo.DestroyObjectImmediate(obj);
        }
    }

    private static void CheckAndSetupScene()
    {
        if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;

        // Nunca popula uma cena "Untitled" vazia — garante que a SampleScene esteja aberta
        if (!EnsureSampleSceneOpen()) return;

        var activeScene = EditorSceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(activeScene.path) || activeScene.name != "SampleScene") return;

        GameObject cenario = GameObject.Find("Cenario_Vila");
        if (cenario != null)
        {
            Undo.DestroyObjectImmediate(cenario);
            EditorSceneManager.MarkSceneDirty(activeScene);
            EditorSceneManager.SaveScene(activeScene);
        }

        bool hasLyra = GameObject.Find("NPC_GuardaLyra") != null;
        bool hasInimigos = GameObject.Find("Inimigos_Mapa") != null || GameObject.Find("Pirata_Esqueleto_1") != null;

        if (!hasLyra || !hasInimigos)
        {
            PopulateScene(false);
        }
        else
        {
            FixExistingNPCHairAlignment();
        }
    }

    public static void PopulateScene(bool forceSave)
    {
        if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;

        var scene = EditorSceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(scene.path) || scene.name != "SampleScene")
        {
            Debug.LogWarning("Abra a cena Assets/Scenes/SampleScene.unity antes de configurar.");
            return;
        }

        GameObject cenario = GameObject.Find("Cenario_Vila");
        if (cenario != null)
        {
            Undo.DestroyObjectImmediate(cenario);
        }

        ConfigurePlayer();
        ConfigureNPC1();
        EnsureCoreManagers();
        EnsureAdditionalNPCs();
        FixExistingNPCHairAlignment();
        EnsureMapEnemies();

        EditorSceneManager.MarkSceneDirty(scene);
        if (forceSave)
        {
            EditorSceneManager.SaveScene(scene);
        }
    }

    private static void FixExistingNPCHairAlignment()
    {
        string[] npcNames = new string[] { "NPC_GuardaLyra", "NPC_FerreiroGoran", "NPC_Maya" };
        Sprite bodySprite = GetSpriteFromStrip("Sprites/NPC/base_idle_strip9", 0);
        Sprite[] hairs = new Sprite[]
        {
            GetSpriteFromStrip("Sprites/NPC/spikeyhair_idle_strip9", 0),
            GetSpriteFromStrip("Sprites/NPC/curlyhair_idle_strip9", 0),
            GetSpriteFromStrip("Sprites/NPC/mophair_idle_strip9", 0)
        };

        for (int i = 0; i < npcNames.Length; i++)
        {
            GameObject npc = GameObject.Find(npcNames[i]);
            if (npc == null) continue;

            Transform bodyT = npc.transform.Find("body");
            if (bodyT != null)
            {
                bodyT.localPosition = Vector3.zero;
                bodyT.localScale = Vector3.one;
                SpriteRenderer bsr = bodyT.GetComponent<SpriteRenderer>();
                if (bsr != null && bodySprite != null) bsr.sprite = bodySprite;
            }

            Transform hairT = npc.transform.Find("hair");
            if (hairT != null)
            {
                hairT.localPosition = Vector3.zero;
                hairT.localScale = Vector3.one;
                SpriteRenderer hsr = hairT.GetComponent<SpriteRenderer>();
                if (hsr != null && hairs[i] != null) hsr.sprite = hairs[i];
            }
        }
    }

    private static void ConfigurePlayer()
    {
        Player player = Object.FindAnyObjectByType<Player>();
        if (player != null)
        {
            if (player.GetComponent<PlayerCombat>() == null)
            {
                player.gameObject.AddComponent<PlayerCombat>();
                EditorUtility.SetDirty(player.gameObject);
            }
        }
    }

    private static void ConfigureNPC1()
    {
        GameObject npc1 = GameObject.Find("NPC_1");
        if (npc1 == null) return;

        NPC npcComp = npc1.GetComponent<NPC>();
        if (npcComp == null)
        {
            npcComp = npc1.AddComponent<NPC>();
        }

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
            CircleCollider2D col = npc1.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;
            col.isTrigger = false;
        }

        EditorUtility.SetDirty(npc1);
    }

    private static void EnsureCoreManagers()
    {
        if (Object.FindAnyObjectByType<GameManager>() == null && GameObject.Find("GameManager") == null)
        {
            GameObject gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();
            Undo.RegisterCreatedObjectUndo(gm, "Create GameManager");
        }

        if (Object.FindAnyObjectByType<DialogueUI>() == null && GameObject.Find("DialogueUI") == null)
        {
            GameObject dui = new GameObject("DialogueUI");
            dui.AddComponent<DialogueUI>();
            Undo.RegisterCreatedObjectUndo(dui, "Create DialogueUI");
        }

        if (Object.FindAnyObjectByType<UIManager>() == null && GameObject.Find("UIManager") == null)
        {
            GameObject ui = new GameObject("UIManager");
            ui.AddComponent<UIManager>();
            Undo.RegisterCreatedObjectUndo(ui, "Create UIManager");
        }
    }

    private static void EnsureAdditionalNPCs()
    {
        Sprite bodySprite  = GetSpriteFromStrip("Sprites/NPC/base_idle_strip9", 0);
        Sprite spikeyHair  = GetSpriteFromStrip("Sprites/NPC/spikeyhair_idle_strip9", 0);
        Sprite curlyHair   = GetSpriteFromStrip("Sprites/NPC/curlyhair_idle_strip9", 0);
        Sprite mopHair     = GetSpriteFromStrip("Sprites/NPC/mophair_idle_strip9", 0);
        Sprite npcPortrait = Resources.Load<Sprite>("UI/NPC");

        // 1. Guarda Lyra (saída norte da praça)
        if (GameObject.Find("NPC_GuardaLyra") == null)
        {
            Vector3 pos = new Vector3(-1.8f, 2.0f, 0f);
            GameObject lyra = CreateNPCVisual("NPC_GuardaLyra", pos, bodySprite, spikeyHair, new Color(0.2f, 0.5f, 0.9f));
            NPC npc = lyra.AddComponent<NPC>();
            npc.npcName = "Guarda Lyra";
            npc.npcRole = "Defensora da Vila";
            npc.portrait = npcPortrait;
            npc.isHealer = true;
            npc.interactionDistance = 2.5f;

            npc.dialogueNotStarted = new string[]
            {
                "Atenção, viajante! Os piratas esqueletos estão espalhados por todo o território da ilha.",
                "Dica de Combate: Pressione [ESPAÇO] ou [BOTÃO ESQUERDO DO MOUSE] para golpear com sua espada!",
                "Se você se ferir explorando o mapa, venha falar comigo e restaurarei 100% da sua vida gratuitamente!",
                "Fale primeiro com o Prefeito Gordon na praça para aceitar a missão de defesa."
            };
            npc.dialogueInProgress = new string[]
            {
                "Mantenha a guarda alta ao explorar as terras distantes! Não se deixe cercar por vários esqueletos.",
                "Deixe-me curar suas feridas de batalha! (Vida Restaurada!)"
            };
            npc.dialogueCanTurnIn = new string[]
            {
                "Excelente trabalho em combate! Vi os piratas recuando.",
                "Vá até o Prefeito Gordon para relatar sua vitória!"
            };
            npc.dialogueCompleted = new string[]
            {
                "Com defensores como você, nossa ilha nunca cairá! Bom trabalho, guerreiro."
            };

            Undo.RegisterCreatedObjectUndo(lyra, "Create NPC_GuardaLyra");
        }

        // 2. Ferreiro Goran (saída leste da praça)
        if (GameObject.Find("NPC_FerreiroGoran") == null)
        {
            Vector3 pos = new Vector3(3.5f, -2.5f, 0f);
            GameObject goran = CreateNPCVisual("NPC_FerreiroGoran", pos, bodySprite, curlyHair, new Color(0.85f, 0.45f, 0.1f));
            NPC npc = goran.AddComponent<NPC>();
            npc.npcName = "Ferreiro Goran";
            npc.npcRole = "Mestre da Forja";
            npc.portrait = npcPortrait;
            npc.interactionDistance = 2.5f;

            npc.dialogueNotStarted = new string[]
            {
                "Hahaha! O que traz você por aqui, jovem?",
                "Minha forja prepara o melhor aço da região. Para quebrar esses ossos piratas, basta timing e coragem!",
                "Eles estão espalhados pelas planícies a leste e ao sul. Vá falar com o Prefeito Gordon para ajudar a ilha!"
            };
            npc.dialogueInProgress = new string[]
            {
                "Sinta o peso da sua lâmina! Não hesite ao atacar.",
                "Eles usam espadas lentas: dê um golpe com [ESPAÇO] assim que se aproximarem e recue!",
                "Quebre a espinha desses piratas por nós!"
            };
            npc.dialogueCanTurnIn = new string[]
            {
                "Um verdadeiro espadachim dos mares! Vi a poeira subir de longe com seus golpes.",
                "O Prefeito está esperando por você para comemorar!"
            };
            npc.dialogueCompleted = new string[]
            {
                "Essa espada serviu muito bem em suas mãos. Nunca se esqueça da disciplina da forja!"
            };

            Undo.RegisterCreatedObjectUndo(goran, "Create NPC_FerreiroGoran");
        }

        // 3. Maya (perto do lago / praça)
        if (GameObject.Find("NPC_Maya") == null)
        {
            Vector3 pos = new Vector3(2.5f, 1.0f, 0f);
            GameObject maya = CreateNPCVisual("NPC_Maya", pos, bodySprite, mopHair, new Color(0.95f, 0.85f, 0.3f));
            NPC npc = maya.AddComponent<NPC>();
            npc.npcName = "Maya";
            npc.npcRole = "Moradora da Ilha";
            npc.portrait = npcPortrait;
            npc.interactionDistance = 2.5f;

            npc.dialogueNotStarted = new string[]
            {
                "Socorro! Há criaturas assustadoras surgindo pelos campos abertos da ilha!",
                "Eles vieram em barcos e estão por toda a costa norte e oeste!",
                "Por favor, fale com o Prefeito Gordon para nos salvar!"
            };
            npc.dialogueInProgress = new string[]
            {
                "Cuidado ao explorar os campos distantes! Os esqueletos costumam emboscar viajantes desprevenidos.",
                "Estamos todos torcendo para que você consiga derrotá-los!"
            };
            npc.dialogueCanTurnIn = new string[]
            {
                "Você conseguiu?! É verdade?! Os piratas foram derrotados!",
                "Muito obrigada! Você é o herói da Vila dos Moinhos!"
            };
            npc.dialogueCompleted = new string[]
            {
                "Agora podemos explorar os campos da ilha em paz novamente. Obrigada por tudo!"
            };

            Undo.RegisterCreatedObjectUndo(maya, "Create NPC_Maya");
        }
    }

    private static void EnsureMapEnemies()
    {
        GameObject enemiesGroup = GameObject.Find("Inimigos_Mapa");
        if (enemiesGroup != null && enemiesGroup.transform.childCount > 5) return;

        if (enemiesGroup == null)
        {
            enemiesGroup = new GameObject("Inimigos_Mapa");
            Undo.RegisterCreatedObjectUndo(enemiesGroup, "Create Inimigos_Mapa");
        }

        // 1. Inimigos da Região Inicial (arredores da vila)
        SpawnEnemyAt("Pirata_Vila_Norte", new Vector3(-4.5f, 3.5f, 0f), 40, 15, 2.0f, enemiesGroup.transform);
        SpawnEnemyAt("Pirata_Vila_Leste", new Vector3(6.5f, -1.0f, 0f), 40, 15, 2.2f, enemiesGroup.transform);
        SpawnEnemyAt("Pirata_Vila_Sul",   new Vector3(-3.5f, -4.5f, 0f), 40, 15, 2.1f, enemiesGroup.transform);

        // 2. Região Norte Distante (Y: +12 a +35)
        SpawnEnemyAt("Pirata_Norte_1", new Vector3(-8.0f, 15.0f, 0f), 40, 15, 2.0f, enemiesGroup.transform);
        SpawnEnemyAt("Pirata_Norte_2", new Vector3(10.0f, 18.0f, 0f), 40, 15, 2.2f, enemiesGroup.transform);
        SpawnEnemyAt("Pirata_Norte_3", new Vector3(-20.0f, 25.0f, 0f), 45, 16, 2.1f, enemiesGroup.transform);
        SpawnEnemyAt("Pirata_Norte_4", new Vector3(18.0f, 30.0f, 0f), 45, 16, 2.3f, enemiesGroup.transform);
        SpawnEnemyAt("Capitao_Norte_Boss", new Vector3(0.0f, 35.0f, 0f), 70, 22, 2.4f, enemiesGroup.transform, true);

        // 3. Região Sul Distante (Y: -12 a -35)
        SpawnEnemyAt("Pirata_Sul_1", new Vector3(-10.0f, -15.0f, 0f), 40, 15, 2.0f, enemiesGroup.transform);
        SpawnEnemyAt("Pirata_Sul_2", new Vector3(12.0f, -18.0f, 0f), 40, 15, 2.2f, enemiesGroup.transform);
        SpawnEnemyAt("Pirata_Sul_3", new Vector3(-22.0f, -28.0f, 0f), 45, 16, 2.1f, enemiesGroup.transform);
        SpawnEnemyAt("Pirata_Sul_4", new Vector3(20.0f, -30.0f, 0f), 45, 16, 2.3f, enemiesGroup.transform);
        SpawnEnemyAt("Capitao_Sul_Boss", new Vector3(-5.0f, -38.0f, 0f), 65, 20, 2.3f, enemiesGroup.transform, true);

        // 4. Região Leste Distante (X: +15 a +45)
        SpawnEnemyAt("Pirata_Leste_1", new Vector3(18.0f, 5.0f, 0f), 40, 15, 2.1f, enemiesGroup.transform);
        SpawnEnemyAt("Pirata_Leste_2", new Vector3(25.0f, -8.0f, 0f), 45, 16, 2.2f, enemiesGroup.transform);
        SpawnEnemyAt("Pirata_Leste_3", new Vector3(35.0f, 12.0f, 0f), 45, 16, 2.2f, enemiesGroup.transform);
        SpawnEnemyAt("Pirata_Leste_4", new Vector3(42.0f, -15.0f, 0f), 45, 16, 2.4f, enemiesGroup.transform);
        SpawnEnemyAt("Capitao_Leste_Boss", new Vector3(38.0f, 0.0f, 0f), 65, 20, 2.4f, enemiesGroup.transform, true);

        // 5. Região Oeste Distante (X: -15 a -45)
        SpawnEnemyAt("Pirata_Oeste_1", new Vector3(-18.0f, 6.0f, 0f), 40, 15, 2.0f, enemiesGroup.transform);
        SpawnEnemyAt("Pirata_Oeste_2", new Vector3(-26.0f, -6.0f, 0f), 45, 16, 2.2f, enemiesGroup.transform);
        SpawnEnemyAt("Pirata_Oeste_3", new Vector3(-36.0f, 15.0f, 0f), 45, 16, 2.3f, enemiesGroup.transform);
        SpawnEnemyAt("Pirata_Oeste_4", new Vector3(-42.0f, -18.0f, 0f), 45, 16, 2.4f, enemiesGroup.transform);
        SpawnEnemyAt("Capitao_Oeste_Boss", new Vector3(-35.0f, -2.0f, 0f), 65, 20, 2.4f, enemiesGroup.transform, true);
    }

    private static void SpawnEnemyAt(string name, Vector3 pos, int hp, int dmg, float speed, Transform parent, bool isBoss = false)
    {
        if (GameObject.Find(name) != null) return;
        GameObject skel = CreateSkeletonEnemy(name, pos, hp, dmg, speed, isBoss);
        if (parent != null) skel.transform.SetParent(parent);
    }

    private static GameObject CreateNPCVisual(string name, Vector3 position, Sprite body, Sprite hair, Color hairColor)
    {
        GameObject root = new GameObject(name);
        root.transform.position = position;

        // Corpo
        GameObject bodyObj = new GameObject("body");
        bodyObj.transform.SetParent(root.transform, false);
        SpriteRenderer bsr = bodyObj.AddComponent<SpriteRenderer>();
        bsr.sprite = body;
        bsr.sortingOrder = 10;

        // Cabelo (mesmo tamanho 96x64 do corpo com pivo central)
        if (hair != null)
        {
            GameObject hairObj = new GameObject("hair");
            hairObj.transform.SetParent(root.transform, false);
            SpriteRenderer hsr = hairObj.AddComponent<SpriteRenderer>();
            hsr.sprite = hair;
            hsr.color = hairColor;
            hsr.sortingOrder = 11;
        }

        // Colisor
        CircleCollider2D col = root.AddComponent<CircleCollider2D>();
        col.radius = 0.45f;
        col.isTrigger = false;

        return root;
    }

    private static GameObject CreateSkeletonEnemy(string name, Vector3 position, int hp, int dmg, float speed, bool isBoss = false)
    {
        GameObject skel = new GameObject(name);
        skel.transform.position = position;

        SpriteRenderer sr = skel.AddComponent<SpriteRenderer>();
        Sprite idleFirst = GetSpriteFromStrip("Sprites/Skeleton/skeleton_idle_strip6", 0);
        sr.sprite = idleFirst;
        sr.sortingOrder = 10;

        if (isBoss)
        {
            skel.transform.localScale = new Vector3(1.35f, 1.35f, 1f);
            sr.color = new Color(1f, 0.85f, 0.7f);
        }

        Rigidbody2D rb = skel.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.linearDamping = 5f;

        CircleCollider2D col = skel.AddComponent<CircleCollider2D>();
        col.radius = 0.4f;
        col.offset = new Vector2(0f, -0.1f);

        EnemyAI ai = skel.AddComponent<EnemyAI>();
        ai.enemyName = isBoss ? "Capitão Esqueleto Barbafria" : "Pirata Esqueleto";
        ai.maxHealth = hp;
        ai.currentHealth = hp;
        ai.attackDamage = dmg;
        ai.moveSpeed = speed;
        ai.detectionRadius = isBoss ? 7.0f : 5.5f;
        ai.attackRange = isBoss ? 1.4f : 1.1f;

        Undo.RegisterCreatedObjectUndo(skel, "Create " + name);
        return skel;
    }

    private static Sprite GetSpriteFromStrip(string resourcePath, int index)
    {
        Sprite[] sprites = Resources.LoadAll<Sprite>(resourcePath);
        if (sprites != null && sprites.Length > index)
        {
            return sprites[index];
        }
        return null;
    }
}
