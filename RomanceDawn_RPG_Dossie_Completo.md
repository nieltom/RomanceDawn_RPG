# Dossiê Técnico Completo — Projeto `RomanceDawn_RPG`

> **Como usar este documento com o Gemini:**  
> Copie todo o conteúdo deste arquivo (ou anexe-o diretamente na conversa com o Gemini). A Seção 1 contém o **Prompt de Sistema/Contexto** pronto para instruir o Gemini a atuar como especialista absoluto do projeto, respondendo qualquer dúvida e informando sempre o caminho exato de cada arquivo, script, cena, prefab, sprite ou configuração.

---

## 1. Instrução para o Gemini (Prompt de Especialista)

Você é um **engenheiro especialista no projeto `RomanceDawn_RPG`**, um RPG de ação 2D top-down desenvolvido em **Unity `6000.6.5f1`**, localizado no disco em:
`C:\Users\nielt\Downloads\RomanceDawn_RPG`

Use exclusivamente os fatos técnicos documentados abaixo para responder a qualquer pergunta sobre arquitetura, mecânicas, scripts, cena, assets, animações, configurações, bugs conhecidos e caminhos de arquivos.
Regras para suas respostas:
1. **Sempre informe os caminhos exatos** dos arquivos relevantes (ex.: `Assets/_Game/Scripts/PlayerCombat.cs` ou o caminho completo `C:\Users\nielt\Downloads\RomanceDawn_RPG\Assets\_Game\Scripts\PlayerCombat.cs`).
2. Ao citar comportamento de código, referencie o nome exato da classe, método, variável/campo, valor numérico e evento.
3. Quando houver diferença entre o estado salvo atualmente em `Assets/Scenes/SampleScene.unity` e o que está codificado em `DemoInitializer.cs` ou `Editor/DemoSceneSetup.cs`, deixe essa distinção explícita.
4. Se o usuário perguntar sobre algo que **não existe** ou **não foi implementado ainda** (ex.: áudio/SFX, sistema de inventário, salvamento em disco, uso dos sprites de ataque do player), informe claramente a ausência e aponte os assets já presentes no projeto que poderiam ser usados para implementá-lo.

---

## 2. Visão Geral, Conceito e Metadados do Projeto

- **Caminho raiz do projeto:** `C:\Users\nielt\Downloads\RomanceDawn_RPG`
- **Versão da Unity:** `6000.6.5f1` (revisão `3ff58d469c8a`) — definido em `ProjectSettings/ProjectVersion.txt`
- **Nome do Produto:** `RomanceDawn_RPG` (`companyName: DefaultCompany`) — `ProjectSettings/ProjectSettings.asset`
- **Descrição original do autor (`LEMBRETE.txt` na raiz):**
  > *"Conforme combinado prefiamente o projeto consiste em um rpg top-down com sistema de batalha ao inves de um jogo de plataforma. Foi muito gratificante conseguir realizar este projeto mesmo que seja apenas um pedacinho do que eu almejava, com certeza darei sequencia no projeto posteriormente."*
- **Tema e Premissa do Jogo:** RPG top-down 2D com temática de aventura/piratas inspirada em *Romance Dawn* (*Vila dos Moinhos* / *Ilha dos Moinhos*). O jogador explora uma ilha povoada por NPCs, aceita a missão principal com o **Prefeito Gordon** para derrotar **3 Piratas Esqueletos**, enfrenta inimigos com espada em tempo real, pode se curar gratuitamente com a **Guarda Lyra** e retorna ao prefeito para concluir a missão e exibir a tela de vitória.
- **Pipeline de Renderização:** Universal Render Pipeline (URP) `17.6.0` configurado para **2D Renderer** (`Assets/Settings/UniversalRP.asset` apontando para `Assets/Settings/Renderer2D.asset`).
- **Resolução e Tela (`ProjectSettings/ProjectSettings.asset`):**
  - `defaultScreenWidth`: `1920`, `defaultScreenHeight`: `1080` (Web: `960x600`)
  - `fullscreenMode`: `1`
  - `m_ActiveColorSpace`: `1` (Linear)
- **Sistema de Input (`ProjectSettings/ProjectSettings.asset`):**
  - `activeInputHandler: 2` (**Both** — aceita tanto o novo Input System quanto o Input Manager legado).
  - *Importante:* Embora `Assets/Settings/InputSystem_Actions.inputactions` exista no projeto, **todos os scripts de gameplay e UI atuais usam o `UnityEngine.Input` legado** (`Input.GetAxisRaw`, `Input.GetKeyDown`, `Input.GetMouseButtonDown`).
- **Build Settings (`ProjectSettings/EditorBuildSettings.asset`):**
  - Apenas 1 cena incluída e habilitada no build: `Assets/Scenes/SampleScene.unity` (GUID `8c9cfa26abfee488c85f1582747f6a02`).
- **Tags, Layers e Sorting Layers (`ProjectSettings/TagManager.asset`):**
  - **Tags customizadas:** Nenhuma (`tags: []`). Todos os GameObjects da cena usam `Untagged`, exceto `Main Camera` que usa a tag embutida `MainCamera`.
  - **Layers:** Apenas as padrão (`0: Default`, `1: TransparentFX`, `2: Ignore Raycast`, `4: Water`, `5: UI`).
  - **Sorting Layers:** Apenas `Default` (ID `0`). A ordenação visual é feita via `sortingOrder` nos `SpriteRenderer`, `TilemapRenderer` e `MeshRenderer`.

---

## 3. Pacotes Instalados (`Packages/manifest.json`)

| Pacote | Versão | Uso no Projeto |
| :--- | :--- | :--- |
| `com.unity.render-pipelines.universal` | `17.6.0` | Renderização 2D URP e `Light2D` (`Global Light 2D`) |
| `com.unity.cinemachine` | `6.6.0` | Câmera seguindo o jogador (`CinemachineBrain` + `CinemachineCamera` + `CinemachineFollow`) |
| `com.unity.inputsystem` | `1.20.0` | Instalado + `.inputactions` criado, mas scripts usam `UnityEngine.Input` legado |
| `com.unity.ugui` | `2.6.0` | Canvas, Image, Text, Button criados dinamicamente em runtime (`UIManager` e `DialogueUI`) |
| `com.unity.2d.tilemap` | `1.0.0` | Grid e 5 Tilemaps do mapa da ilha em `SampleScene.unity` |
| `com.unity.2d.tilemap.extras` | `9.0.1` | Extras para Tilemap/paletas |
| `com.unity.2d.sprite` | `1.0.0` | Fatiamento de spritesheets (Multiple) |
| `com.unity.2d.animation` | `16.0.1` | Suporte a animação 2D |
| `com.unity.2d.aseprite` | `6.0.0` | Importador Aseprite |
| `com.unity.2d.psdimporter` | `15.0.1` | Importador PSD |
| `com.unity.2d.spriteshape` | `16.0.0` | SpriteShape 2D |
| `com.unity.2d.tooling` | `4.0.1` | Ferramentas 2D |
| `com.unity.timeline` | `6.6.0` | Timeline |
| `com.unity.visualscripting` | `1.9.12` | Visual Scripting |
| `com.unity.test-framework` | `1.8.0` | Framework de testes |
| `com.unity.ai.assistant` | `2.20.0-pre.2` | Unity AI Assistant |
| `com.unity.ai.inference` | `2.6.1` | Unity AI Inference |
| `com.unity.collab-proxy` | `2.13.6` | Version Control |
| `com.unity.ide.visualstudio` / `com.unity.ide.rider` | `2.0.26` / `3.0.38` | Integração com IDEs |
| `com.unity.learn.iet-framework` | `6.0.7` | In-Editor Tutorials |
| `com.unity.pipeline` | `0.8.0-exp.1` | Pipeline package |

*(Além dos módulos padrão `com.unity.modules.*` em `1.0.0`, incluindo `physics2d`, `tilemap`, `ui`, `animation`, `audio`, etc.)*

---

## 4. Mapa Completo de Pastas e Arquivos (Caminhos Exatos)

Raiz: `C:\Users\nielt\Downloads\RomanceDawn_RPG`

### 4.1 Raiz e Configurações
- `LEMBRETE.txt` — Nota pessoal sobre a mudança de plataforma para RPG top-down.
- `Packages/manifest.json` e `Packages/packages-lock.json` — Dependências.
- `ProjectSettings/` — `ProjectVersion.txt`, `ProjectSettings.asset`, `TagManager.asset`, `EditorBuildSettings.asset`, `Physics2DSettings.asset`, `InputManager.asset`, `GraphicsSettings.asset`, `QualitySettings.asset`, `AudioManager.asset`, `TimeManager.asset`, `URPProjectSettings.asset`, etc.
- `GeneratedAssets/` — Pastas `ac8cc8142f873ba459b3bd6d5b9da95b_deleted/` e `f3d7eefc88662184ba9fb5e254d50ae9/` (vazias).
- `UserSettings/` — Configurações de layout do editor (`Layouts/default-6000.dwlt`), PlayMode e ferramentas de IA do Unity.
- `Library/`, `Logs/`, `Temp/` — Pastas geradas automaticamente pelo Unity Editor.

### 4.2 `Assets/` — Cenas e Settings
- `Assets/Scenes/SampleScene.unity` — **Única cena jogável do projeto** (~4,9 MB).
- `Assets/Settings/DefaultVolumeProfile.asset` — Profile padrão de Volume URP.
- `Assets/Settings/InputSystem_Actions.inputactions` — Asset do Input System com maps `Player` (`Move`, `Look`, `Attack`, `Interact`, `Crouch`, `Jump`, `Previous`, `Next`, `Sprint`) e `UI` (`Navigate`, `Submit`, `Cancel`, `Point`, `Click`, `RightClick`, `MiddleClick`, `ScrollWheel`, `TrackedDevicePosition`, `TrackedDeviceOrientation`).
- `Assets/Settings/Lit2DSceneTemplate.scenetemplate` — Template de cena Lit 2D.
- `Assets/Settings/Renderer2D.asset` — Renderer 2D do URP.
- `Assets/Settings/UniversalRP.asset` — Asset principal do URP.
- `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset` — Configurações globais URP.
- `Assets/Settings/Scenes/URP2DSceneTemplate.unity` — Cena de template URP 2D (não utilizada no build).

### 4.3 `Assets/_Game/Scripts/` — Código C#
- `Assets/_Game/Scripts/GameManager.cs` (GUID: `7dbac2fd3b84447ca99b543fdf87f6c8`)
- `Assets/_Game/Scripts/Player.cs` (GUID: `fea9c41c04ef7f844aea64b999f50c90`)
- `Assets/_Game/Scripts/PlayerAnime.cs` (GUID: `be9f3930e09cae44cac0782c4935f962`)
- `Assets/_Game/Scripts/PlayerCombat.cs` (GUID: `f4ce712aa3764239bde937de219b0c5a`)
- `Assets/_Game/Scripts/NPC.cs` (GUID: `acbe2cf59c7947c9a63b1e615ec3218f`)
- `Assets/_Game/Scripts/EnemyAI.cs` (GUID: `4886f040183a4f1b8132637cfe622813`)
- `Assets/_Game/Scripts/DialogueUI.cs` (GUID: `a1703a16942f4accafdffbbd097845a1`)
- `Assets/_Game/Scripts/UIManager.cs` (GUID: `7ba2d4cc7d94441cbe2e576c0367510f`)
- `Assets/_Game/Scripts/FloatingText.cs` (GUID: `96385e0ffba84b7b859ee21cf233f276`)
- `Assets/_Game/Scripts/DemoInitializer.cs` (GUID: `7c2aea68e39748fab419b0837ac0a138`)
- `Assets/_Game/Scripts/Editor/DemoSceneSetup.cs` (GUID: `5d13fe45b81045a587428f52de2eb0e5`)

### 4.4 `Assets/_Game/Animations/`
- `Assets/_Game/Animations/Actors/Player/Player.controller` (GUID: `a578c878c9823c74aa89801105628cd1`)
- `Assets/_Game/Animations/Actors/Player/idle.anim` (GUID: `6094bb4703c3e1d419ef9d80d42af1c6`)
- `Assets/_Game/Animations/Actors/Player/walking.anim` (GUID: `ef83f4cf381d3ac47a6ba67f610028a6`)
- `Assets/_Game/Animations/Actors/NPC_1/NPC_1.controller` (GUID: `0b8c58d750d995e42ac7b4dd785019b2`)
- `Assets/_Game/Animations/Actors/NPC_1/IDLE.anim` (GUID: `6be6cbb1e289b0f4b94827ded5a15537`)
- `Assets/_Game/Animations/Actors/Enemy/` — **Pasta vazia** (as animações dos esqueletos são feitas por código em `EnemyAI.cs` usando `Resources.LoadAll`).

### 4.5 `Assets/_Game/Prefabs/` e `Assets/_Game/Tiles/`
- `Assets/_Game/Prefabs/` — **Pasta vazia** (entidades são instanciadas na cena ou montadas dinamicamente via `DemoInitializer.cs` / `DemoSceneSetup.cs`).
- `Assets/_Game/Tiles/BaseMarinha_Palette.prefab` — Tile Palette (`Layer1`, `BaseMarinha_Palette`, `Palette Settings`).
- `Assets/_Game/Sprites/TileMap/TileSet.prefab` — Tile Palette (`Layer1`, `TileSet`, `Palette Settings`).
- `Assets/_Game/Sprites/TileMap/SunnysideWorld_Tileset_V0.1_0.asset` até `_417.asset` — **418 arquivos `.asset`** de Tiles fatiados do tileset.

### 4.6 `Assets/_Game/Resources/` (Carregados dinamicamente em runtime)
- **Fonte (`Assets/_Game/Resources/Fonts/`):**
  - `GameFont.ttf` (1.036.584 bytes) — carregada via `Resources.Load<Font>("Fonts/GameFont")`.
- **Sprites de NPC (`Assets/_Game/Resources/Sprites/NPC/`):** todos Multiple, PPU=16, Filter=Point (0), 9 frames:
  - `base_idle_strip9.png`
  - `bowlhair_idle_strip9.png`
  - `curlyhair_idle_strip9.png`
  - `longhair_idle_strip9.png`
  - `mophair_idle_strip9.png`
  - `shorthair_idle_strip9.png`
  - `spikeyhair_idle_strip9.png`
  - `tools_idle_strip9.png`
- **Sprites de Player (`Assets/_Game/Resources/Sprites/Player/`):** *(presentes no projeto, mas ainda não conectados em scripts/Animator)*:
  - `spr_death_strip13.png`
  - `spr_hurt_strip8.png`
  - `spr_sword_strip10.png`
- **Sprites de Esqueleto (`Assets/_Game/Resources/Sprites/Skeleton/`):** carregados via `Resources.LoadAll<Sprite>(...)`, PPU=16, Filter=Point (0):
  - `skeleton_attack_strip7.png`
  - `skeleton_death_strip10.png`
  - `skeleton_hurt_strip7.png`
  - `skeleton_idle_strip6.png`
  - `skeleton_jump_strip10.png` *(não usado em `EnemyAI.cs`)*
  - `skeleton_walk_strip8.png`
- **UI (`Assets/_Game/Resources/UI/`):** PPU=100, Filter=Bilinear (1), SpriteMode=Single (1):
  - `NPC.PNG` (GUID: `aa3e66e76f114848995594620ab1c5c9`) — retrato usado nos diálogos (`Resources.Load<Sprite>("UI/NPC")`).
  - `hud_dialogue.png` — moldura da caixa de diálogo (`Resources.Load<Sprite>("UI/hud_dialogue")`).

### 4.7 `Assets/_Game/UI/` e `Assets/_Game/Sprites/` (Biblioteca de Arte Sunnyside World)
- `Assets/_Game/UI/Dialogue/NPC.PNG` e `hud_dialogue.png` — Cópias fora de `Resources`.
- `Assets/_Game/Sprites/` (raiz):
  - `Example Scene.png`, `Houses_props.png`, `SUNNYSIDE_WORLD_BUILDINGS_V0.01.png`, `SunnysideWorld_Tileset_V0.1.png` (PPU=16, Filter=Point, 418 slices).
- `Assets/_Game/Sprites/Charactera/`: *(usada pelo `Player`)*
  - `New Sprite.png` + 20 strips PNG (`spr_axe_strip10.png`, `spr_carry_strip8.png`, `spr_casting_strip15.png`, `spr_caught_strip10.png`, `spr_death_strip13.png`, `spr_dig_strip13.png`, `spr_doing_strip8.png`, `spr_hammering_strip23.png`, `spr_hurt_strip8.png`, `spr_idle_strip9.png` [GUID `95bce48833a79124d8eb7edcf01c9fb9`, PPU=16], `spr_jump_strip9.png`, `spr_mining_strip10.png`, `spr_reeling_strip13.png`, `spr_roll_strip10.png`, `spr_run_strip8.png`, `spr_swimming_strip12.png`, `spr_sword_strip10.png`, `spr_waiting_strip9.png`, `spr_walking_strip8.png` [GUID `88ff6448fbd75d0468b40c97e8b46994`, PPU=16], `spr_watering_strip5.png`).
- `Assets/_Game/Sprites/CHARACTERS/`:
  - `ANIMATION/BASE CHARACTER/GIF/` (20 GIFs: `spr_attack`, `spr_axe`, `spr_carry`, `spr_casting`, `spr_caught`, `spr_death`, `spr_dig`, `spr_doing`, `spr_hammering`, `spr_hurt`, `spr_idle`, `spr_jump`, `spr_mining`, `spr_reeling`, `spr_roll`, `spr_run`, `spr_swimming`, `spr_waiting`, `spr_walking`, `spr_watering`).
  - `ANIMATION/BASE CHARACTER/PNG/NO_FX/` (9 strips sem FX).
  - `ANIMATION/BASE CHARACTER/PNG/WITH_FX/` (20 strips com FX, PPU=100, Filter=Bilinear).
  - `ANIMATION/DUST_FX/PNG/` (6 strips de poeira: `dust_general_strip9`, `dust_land_sidepuff_strip5`, `dust_land_single_A_strip4`, `dust_land_single_B_strip3`, `dust_land_strip6`, `dust_run_strip8`).
  - `ANIMATION/SKELETON/GIF/` e `PNG/` (6 animações de esqueleto: attack, death, hurt, idle, jump, walk).
  - `EXAMPLES/` (`build a house_small.gif`, `hammershake.gif`).
- `Assets/_Game/Sprites/SUNNYSIDE_WORLD_ASSETS_V0.2/TILESET/SunnysideWorld_Tileset_V0.1.png`.
- `Assets/_Game/Sprites/SUNNYSIDE_WORLD_CHARACTERS_PARTS_V0.3.1/` — **20 pastas de ações** (`ATTACK`, `AXE`, `CARRY`, `CASTING`, `CAUGHT`, `DEATH`, `DIG`, `DOING`, `HAMMERING`, `HURT`, `IDLE`, `JUMP`, `MINING`, `REELING`, `ROLL`, `RUN`, `SWIMMING`, `WAITING`, `WALKING`, `WATERING`), cada uma contendo 8 arquivos modulares (`base_*`, `bowlhair_*`, `curlyhair_*`, `longhair_*`, `mophair_*`, `shorthair_*`, `spikeyhair_*`, `tools_*`). *(A pasta `IDLE/` fornece os sprites usados no `NPC_1/IDLE.anim`.)*
- `Assets/_Game/Sprites/SUNNYSIDE_WORLD_CHIMNEYSMOKE/` — `SUNNYSIDE_WORLD_CHIMNEYSMOKE_MOCKUP.gif` + `chimneysmoke_01` a `05` (GIF + `strip30.png`).
- `Assets/_Game/Sprites/SUNNYSIDEWORLD_UI_V1.0/` — `SUNNYSIDE_WORLD_UI_V1.png`, ícones e barras em `ASSETS/` (setas, ferramentas, barras azul/verde/vermelha, cursores, expressões, mãos, corações/felicidade, itemdisc, labels, selectbox) e `ASSETS/9slice_box_white/` (`dt_box_9slice_*`, `lt_box_9slice_*`, `w_box_9slice_*`).

---

## 5. Anatomia Exata da Cena `Assets/Scenes/SampleScene.unity`

Abaixo está **cada GameObject atualmente salvo** em `Assets/Scenes/SampleScene.unity`, com hierarquia, coordenadas, componentes e valores serializados reais.

### 5.1 Câmera e Iluminação
1. **`Main Camera`** (Tag: `MainCamera`)
   - `Transform`: `pos = (0, -3, -10)`
   - `Camera`: `orthographic = true` (`1`), `orthographic size = 12.411399`
   - `AudioListener`
   - `UniversalAdditionalCameraData` (URP) — `m_RenderShadows = 1`, `m_RenderPostProcessing = 0`, `m_Antialiasing = 0`
   - `CinemachineBrain` — `UpdateMethod = 2`, `BlendUpdateMethod = 0`, `DefaultBlend` (`Style = 1`, `Time = 2`)
   - **Filho: `CinemachineCamera`**
     - `Transform`: `localPosition = (0, 0, 0)`
     - `CinemachineCamera`: `TrackingTarget = Player`, `Lens.OrthographicSize = 12.411399`, `NearClipPlane = 0.1`, `FarClipPlane = 5000`
     - `CinemachineFollow`: `BindingMode = 4`, `PositionDamping = (1, 1, 1)`, `FollowOffset = (0, 0, -10)`
2. **`Global Light 2D`**
   - `Transform`: `pos = (0, -0.09, 0)`
   - `Light2D`: `m_LightType = 4` (Global), `m_Color = (1, 1, 1, 1)`, `m_Intensity = 1`, `m_ShadowsEnabled = 0`, `m_ApplyToSortingLayers = [Default]`.

### 5.2 Mundo e Mapa (`Grid`)
- **`Grid`** — `pos = (0, 0, 0)`, `cellSize = (1, 1, 0)`, `cellGap = (0, 0, 0)`, `cellLayout = 0` (Rectangle).
  - **`Grass`** (`Tilemap` + `TilemapRenderer`): `sortOrder = -2`, `origin = (-62, -48, 0)`, `size = (121, 103, 1)`, **`12.463` tiles pintados**. (Base do terreno cobrindo aproximadamente X de `-62` a `+58`, Y de `-48` a `+54`).
  - **`Ground`** (`Tilemap` + `TilemapRenderer`): `sortOrder = -1`, `origin = (-54, -36, 0)`, `size = (107, 89, 1)`, **`475` tiles pintados** (caminhos/estradas/areia).
  - **`Water`** (`Tilemap` + `TilemapRenderer` + `TilemapCollider2D` + `Rigidbody2D` + `CompositeCollider2D`): `sortOrder = -1`, `origin = (-62, -48, 0)`, `size = (121, 59, 1)`, **`1.496` tiles pintados**. Colisão sólida (`isTrigger = 0`, `Rigidbody2D` `bodyType = 2` / Static).
  - **`Props`** (`Tilemap` + `TilemapRenderer` + `TilemapCollider2D` + `Rigidbody2D` + `CompositeCollider2D`): `sortOrder = 0`, `origin = (-62, -36, 0)`, `size = (121, 91, 1)`, **`1.401` tiles pintados** (casas, árvores, arbustos, cercas, etc.). Colisão sólida (`isTrigger = 0`, `Rigidbody2D` `bodyType = 2` / Static).
  - **`Enviroment`** *(nome grafado assim na cena)* (`Tilemap` + `TilemapRenderer`): `sortOrder = 1`, `origin = (-17, -11, 0)`, `size = (31, 26, 1)`, **`0` tiles pintados** (camada vazia reservada para decoração acima dos personagens).

### 5.3 Jogador (`Player`)
- **`Player`**
  - `Transform`: `pos = (0, -3, 0)`
  - `SpriteRenderer`: `sortOrder = 0`, `color = white`, sprite inicial: frame 0 de `Assets/_Game/Sprites/Charactera/spr_idle_strip9.png`
  - `BoxCollider2D`: `isTrigger = 0`, `offset = (0.034417182, 0.0359267)`, `size = (0.67219514, 0.93299174)`
  - `Rigidbody2D`: `bodyType = 0` (Dynamic), `mass = 1`, `linearDamping = 0`, `angularDamping = 0.05`, `gravityScale = 0`, `constraints = 4` (`FreezeRotation` em Z)
  - `Animator`: Controller `Assets/_Game/Animations/Actors/Player/Player.controller`
  - `Player.cs`: `speed = 5`, `canMove = true`, `facingRight = true`, `maxHealth = 100`, `currentHealth = 100`, `invulnerabilityDuration = 0.5`
  - `PlayerAnime.cs`
  - `PlayerCombat.cs`: `attackRate = 2.5`, `attackDamage = 20`, `attackRange = 1.2`, `attackOffset = 0.8`, `enemyLayers = 0`

### 5.4 NPCs Salvos na Cena
Todos usam `portrait = Assets/_Game/Resources/UI/NPC.PNG` e `interactKey = 101` (`KeyCode.E`):
1. **`NPC_1`** (`pos = (2.51, -1.08, 0)`) — **Prefeito Gordon**
   - `Animator`: Controller `Assets/_Game/Animations/Actors/NPC_1/NPC_1.controller` (animado em loop!)
   - `CircleCollider2D`: `radius = 0.5`, `isTrigger = 0`
   - `NPC.cs`: `npcName = "Prefeito Gordon"`, `npcRole = "Líder da Vila dos Moinhos"`, `interactionDistance = 2.5`, `isQuestGiver = 1`, `isHealer = 0`
   - Filhos: `body` (`pos=(0,0,0)`, `sortOrder=0`, `SUNNYSIDE_WORLD_CHARACTERS_PARTS_V0.3.1/IDLE/base_idle_strip9`) e `hair` (`pos=(0.039, 0.06, 0)`, `sortOrder=1`, `mophair_idle_strip9`).
2. **`NPC_GuardaLyra`** (`pos = (-3, 1.2, 0)`) — **Guarda Lyra**
   - `CircleCollider2D`: `radius = 0.45`, `isTrigger = 0`
   - `NPC.cs`: `npcName = "Guarda Lyra"`, `npcRole = "Defensora da Vila"`, `interactionDistance = 2`, `isQuestGiver = 0`, `isHealer = 1`
   - Filhos: `body` (`sortOrder=10`, branco) e `hair` (`sortOrder=11`, `spikeyhair`, cor azul `(0.2, 0.5, 0.9, 1)`). Sem `Animator`.
3. **`NPC_FerreiroGoran`** (`pos = (5.5, -4, 0)`) — **Ferreiro Goran**
   - `CircleCollider2D`: `radius = 0.45`, `isTrigger = 0`
   - `NPC.cs`: `npcName = "Ferreiro Goran"`, `npcRole = "Mestre da Forja"`, `interactionDistance = 2`, `isQuestGiver = 0`, `isHealer = 0`
   - Filhos: `body` (`sortOrder=10`, branco) e `hair` (`sortOrder=11`, `curlyhair`, cor laranja `(0.85, 0.45, 0.1, 1)`). Sem `Animator`.
4. **`NPC_Maya`** (`pos = (-5, -3.5, 0)`) — **Maya**
   - `CircleCollider2D`: `radius = 0.45`, `isTrigger = 0`
   - `NPC.cs`: `npcName = "Maya"`, `npcRole = "Moradora da Ilha"`, `interactionDistance = 2`, `isQuestGiver = 0`, `isHealer = 0`
   - Filhos: `body` (`sortOrder=10`, branco) e `hair` (`sortOrder=11`, `mophair`, cor amarela `(0.95, 0.85, 0.3, 1)`). Sem `Animator`.

### 5.5 Inimigos Salvos na Cena
Todos possuem `SpriteRenderer` (`sortOrder = 10`, sprite inicial `skeleton_idle_strip6[0]`), `Rigidbody2D` (`bodyType = 0` Dynamic, `gravityScale = 0`, `linearDamping = 5`, `FreezeRotation`), `CircleCollider2D` (`radius = 0.4`, `offset = (0, -0.1)`), e `EnemyAI.cs` (`attackCooldown = 1.4`, arrays de sprites vazios na cena para serem preenchidos por `Resources.LoadAll` no `Start()`):

| GameObject | Posição `(x, y, z)` | Scale | `enemyName` | HP | Dano | Velocidade | Raio Detecção | Alcance Ataque | Cor |
| :--- | :--- | :--- | :--- | :---: | :---: | :---: | :---: | :---: | :--- |
| `Pirata_Esqueleto_1` | `(-7.5, 2.5, 0)` | `(1, 1, 1)` | `Pirata Esqueleto` | `40` | `15` | `2.0` | `5` | `1.1` | Branca |
| `Pirata_Esqueleto_2` | `(7.5, 2, 0)` | `(1, 1, 1)` | `Pirata Esqueleto` | `40` | `15` | `2.2` | `5` | `1.1` | Branca |
| `Pirata_Esqueleto_3` | `(-6.5, -1, 0)` | `(1, 1, 1)` | `Pirata Esqueleto` | `40` | `15` | `2.1` | `5` | `1.1` | Branca |
| `Capitao_Esqueleto` | `(0, 5, 0)` | `(1.3, 1.3, 1)` | `Capitão Esqueleto Barbafria` | `65` | `20` | `2.4` | `6.5` | `1.4` | `(1, 0.85, 0.7, 1)` |

### 5.6 Managers e Setup na Cena
- **`GameManager`** (`pos = (0, 0, 0)`) — `GameManager.cs` (`currentQuestState = 0` NotStarted, `skeletonsRequired = 3`, `skeletonsDefeated = 0`, `playerSpawnPosition = (0, -3)`)
- **`DialogueUI`** (`pos = (0, 0, 0)`) — `DialogueUI.cs` (campos de UI nulos no Inspector; constrói o painel em runtime)
- **`UIManager`** (`pos = (0, 0, 0)`) — `UIManager.cs` (constrói todo o HUD/telas em runtime)
- **`DemoInitializer`** (`pos = (0, 0, 0)`) — `DemoInitializer.cs`

---

## 6. Documentação Detalhada de Todos os Scripts C#

### 6.1 `Assets/_Game/Scripts/GameManager.cs`
- **Responsabilidade:** Singleton central de estado da missão (quest), contagem de abates, respawn e eventos globais.
- **Enum `QuestState`:** `NotStarted` (0), `InProgress` (1), `CanTurnIn` (2), `Completed` (3).
- **Campos públicos:**
  - `static GameManager Instance`
  - `currentQuestState = QuestState.NotStarted`, `skeletonsRequired = 3`, `skeletonsDefeated = 0`
  - `player` (`Player`), `playerSpawnPosition = (0f, -3f)`
- **Eventos C# (`event Action`):**
  - `OnQuestStateChanged`
  - `OnQuestProgressChanged` (`Action<int, int>`)
  - `OnPlayerDied`
  - `OnGameWon`
- **Fluxo:**
  - `Awake()`: Garante singleton (destrói duplicatas).
  - `Start()`: Localiza `Player` via `FindAnyObjectByType<Player>()` se nulo e salva `playerSpawnPosition = player.transform.position`.
  - `StartQuest()`: Se `NotStarted`, muda para `InProgress`, zera `skeletonsDefeated`, dispara `OnQuestStateChanged` e `OnQuestProgressChanged`, spawna `FloatingText` amarelo `"Nova Missão: Salvar a Vila!"`.
  - `OnEnemyKilled(EnemyAI enemy)`: Se `InProgress`, incrementa `skeletonsDefeated` e dispara `OnQuestProgressChanged`. Ao atingir `>= skeletonsRequired` (3), muda para `CanTurnIn`, dispara `OnQuestStateChanged` e spawna `FloatingText` verde `"Missão Pronta! Retorne ao Prefeito!"`. *(Obs.: abates antes de falar com o prefeito não contam.)*
  - `CompleteQuest()`: Se `CanTurnIn`, muda para `Completed`, dispara `OnQuestStateChanged` e `OnGameWon`, spawna `FloatingText` ciano `"MISSÃO CONCLUÍDA!"`.
  - `TriggerPlayerDeath()`: Dispara `OnPlayerDied`.
  - `RespawnPlayer()`: Chama `player.Respawn(playerSpawnPosition)`.
  - `HealPlayer(int amount)`: Chama `player.Heal(amount)`.

### 6.2 `Assets/_Game/Scripts/Player.cs`
- **Responsabilidade:** Movimentação top-down 2D, vida, dano, invulnerabilidade, morte e respawn do jogador.
- **Campos públicos:**
  - Movimento: `speed = 5f`, `rig` (`Rigidbody2D`), `canMove = true`, `facingRight = true`, propriedade `Direction` (`Vector2`).
  - Combate/Vida: `maxHealth = 100`, `currentHealth = 100`, `isDead = false`, `isInvulnerable = false`, `invulnerabilityDuration = 0.5f`.
- **Evento:** `event Action<int, int> OnHealthChanged`.
- **Fluxo:**
  - `Start()`: Pega `Rigidbody2D` e `SpriteRenderer` (salva `originalColor`), define `currentHealth = maxHealth` e invoca `OnHealthChanged`.
  - `Update()`: Se `isDead || !canMove`, zera `_direction` e retorna. Lê `new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized`. Atualiza `facingRight` quando `_direction.x > 0.05f` ou `< -0.05f`.
  - `FixedUpdate()`: Se `isDead || !canMove`, zera `rig.linearVelocity`. Caso contrário move via `rig.MovePosition(rig.position + _direction * speed * Time.fixedDeltaTime)`.
  - `TakeDamage(int damage, Vector2 knockbackDirection)`: Ignora se `isDead || isInvulnerable`. Reduz `currentHealth` (clamp >= 0), dispara `OnHealthChanged`, spawna `FloatingText` vermelho `"-{damage}"`, aplica impulso `knockbackDirection.normalized * 5f` (`ForceMode2D.Impulse`). Se `<= 0`, chama `Die()`; senão inicia `DamageFeedbackRoutine()` (pisca sprite em vermelho `Color(1f, 0.3f, 0.3f, 0.7f)` 3 vezes durante `invulnerabilityDuration = 0.5s` enquanto `isInvulnerable = true`).
  - `Heal(int amount)`: Se vivo, soma até `maxHealth`, dispara `OnHealthChanged`, spawna `FloatingText` verde `"+{amount} HP"`.
  - `Die()`: Marca `isDead = true`, `canMove = false`, `_direction = Vector2.zero`, deixa sprite cinza `(0.5, 0.5, 0.5, 0.8)`, spawna `"DERROTADO!"` e chama `GameManager.Instance.TriggerPlayerDeath()`.
  - `Respawn(Vector2 spawnPosition)`: Reseta `isDead = false`, `canMove = true`, `currentHealth = maxHealth`, move para `spawnPosition`, restaura cor, dispara `OnHealthChanged` e spawna `"Renasceu!"`.

### 6.3 `Assets/_Game/Scripts/PlayerAnime.cs`
- **Responsabilidade:** Controla o `Animator` e o espelhamento horizontal do `Player`.
- **Fluxo no `Update()`:**
  - Se `player.Direction.sqrMagnitude > 0`, define `anime.SetInteger("transition", 1)` (`walking`); senão `0` (`idle`).
  - Se `player.Direction.x > 0.05f`, `transform.eulerAngles = (0, 0, 0)`.
  - Se `player.Direction.x < -0.05f`, `transform.eulerAngles = (0, 180, 0)`.

### 6.4 `Assets/_Game/Scripts/PlayerCombat.cs`
- **Responsabilidade:** Ataque corpo a corpo com espada e efeito visual procedural de corte (slash).
- **Campos públicos:** `attackRate = 2.5f` (cooldown `0.4s`), `attackDamage = 20`, `attackRange = 1.2f`, `attackOffset = 0.8f`, `LayerMask enemyLayers`.
- **Controles:** `Space`, `Mouse0` (clique esquerdo) ou `J` (quando `!player.isDead && player.canMove`).
- **Mecânica de `Attack()`:**
  1. Calcula `facingDir` (`Vector2.right` se `player.facingRight`, senão `Vector2.left`) — *apenas esquerda/direita*.
  2. Ponto do golpe: `attackPos = (Vector2)transform.position + facingDir * attackOffset`.
  3. Inicia corrotina `ShowSlashEffect(attackPos, facingDir)` que anima um `LineRenderer` filho (`SlashEffect`, 6 pontos em arco, `startWidth = 0.25f`, `endWidth = 0.05f`, degradê branco-amarelado para azul claro, `sortingOrder = 50`, duração `0.12s`).
  4. Detecta inimigos com `Physics2D.OverlapCircleAll(attackPos, attackRange)` (sem filtrar `enemyLayers`), ignorando o próprio jogador e procurando `EnemyAI` no collider ou parent. Aplica `enemy.TakeDamage(attackDamage, knockback)` onde `knockback = (enemy.transform.position - transform.position).normalized`.
  5. **Fallback por distância:** se `hitAny == false`, varre todos os `EnemyAI` da cena via `FindObjectsByType<EnemyAI>` e acerta qualquer um com `Vector2.Distance(attackPos, enemy.transform.position) <= attackRange`.

### 6.5 `Assets/_Game/Scripts/NPC.cs`
- **Responsabilidade:** Proximidade, prompt `[E] Conversar` no mundo, seleção de falas por `QuestState` e gatilhos de missão/cura.
- **Campos públicos:** `npcName`, `npcRole`, `portrait` (`Sprite`), `interactionDistance = 2.5f`, `interactKey = KeyCode.E`, arrays `dialogueNotStarted`, `dialogueInProgress`, `dialogueCanTurnIn`, `dialogueCompleted`, `isQuestGiver`, `isHealer`.
- **Fluxo:**
  - `Start()`: Cria filho `InteractPrompt` em `localPosition = (0, 1.15f, 0)` com `TextMesh` (`"[E] Conversar"`, `fontSize = 22`, `characterSize = 0.065f`, cor amarela `(1, 0.9, 0.2)`, `sortingOrder = 100`, inicialmente desativado) e localiza o `Player`.
  - `Update()`: Se `DialogueUI.Instance.IsOpen`, oculta `promptObj`. Senão mede distância 2D até o jogador; ao entrar em `<= interactionDistance`, exibe `promptObj`. Ao apertar `interactKey` (`E`) dentro do alcance, chama `Interact()`.
  - `Interact()`: Seleciona o array de falas conforme `GameManager.Instance.currentQuestState` (com fallback caso algum array esteja vazio) e chama `DialogueUI.Instance.StartDialogue(..., OnDialogueFinished)`.
  - `OnDialogueFinished()`:
    - Se `isQuestGiver`: em `NotStarted` chama `GameManager.Instance.StartQuest()`; em `CanTurnIn` chama `GameManager.Instance.CompleteQuest()`.
    - Se `isHealer`: chama `GameManager.Instance.HealPlayer(100)` e spawna `FloatingText` `"Vida Restaurada!"` (ocorre independentemente do estado da quest após finalizar qualquer conversa com a Guarda Lyra).

### 6.6 `Assets/_Game/Scripts/EnemyAI.cs`
- **Responsabilidade:** IA completa dos esqueletos (Idle com patrulha aleatória, Chase, Attack, Hurt, Dead), animação manual por spritesheet e barra de vida flutuante.
- **Enum `EnemyState`:** `Idle`, `Chase`, `Attack`, `Hurt`, `Dead`.
- **Atributos padrão:** `enemyName = "Pirata Esqueleto"`, `maxHealth = 40`, `currentHealth = 40`, `attackDamage = 15`, `moveSpeed = 2.2f`, `detectionRadius = 5.5f`, `attackRange = 1.1f`, `attackCooldown = 1.4f`.
- **Carregamento de Sprites (`LoadSpritesIfEmpty()`):** Se os arrays no Inspector estiverem vazios, carrega via `Resources.LoadAll<Sprite>`:
  - `idleFrames`: `Sprites/Skeleton/skeleton_idle_strip6`
  - `walkFrames`: `Sprites/Skeleton/skeleton_walk_strip8`
  - `attackFrames`: `Sprites/Skeleton/skeleton_attack_strip7`
  - `hurtFrames`: `Sprites/Skeleton/skeleton_hurt_strip7`
  - `deathFrames`: `Sprites/Skeleton/skeleton_death_strip10`
- **Comportamento por Estado:**
  - `Idle`: Se `distanceToPlayer <= detectionRadius && !player.isDead`, transita para `Chase`. Caso contrário, a cada `2–4s` sorteia (50%) um ponto aleatório dentro de raio `2f` do `spawnPoint` (andando a `moveSpeed * 0.5f` @ 6fps) ou fica parado (5fps).
  - `Chase`: Se o jogador morrer ou `distanceToPlayer > detectionRadius * 1.5f`, volta para `Idle`. Se `<= attackRange`, dispara `PerformAttackRoutine()` caso `Time.time >= nextAttackTime`. Senão persegue via `rb.MovePosition` a `moveSpeed` (8fps).
  - `PerformAttackRoutine()`: Trava em `Attack`, define cooldown, vira para o jogador, toca `attackFrames` (10fps, sem loop), aguarda `0.35s`, verifica se `!isDead && !player.isDead && dist <= attackRange * 1.3f` para aplicar `playerComponent.TakeDamage(attackDamage, knockback)`, aguarda mais `0.35s` e retorna para `Chase`.
  - `TakeDamage(damage, knockback)`: Subtrai HP, spawna `FloatingText` amarelo `"-{damage}"`, aplica impulso `knockback.normalized * 4f`, e chama `Die()` se `<= 0` ou `HurtRoutine()` (pisca vermelho `0.2s`, aguarda `+0.15s`, volta para `Chase`).
  - `Die()`: Marca `isDead = true`, `Dead`, destrói `healthBarObj`, desativa `Collider2D`, zera velocidade, toca `deathFrames` (10fps, sem loop), spawna `FloatingText` verde `"DERROTADO!"`, chama `GameManager.Instance.OnEnemyKilled(this)`, aguarda `1.2s`, faz fade out de `0.6s` e chama `Destroy(gameObject)`.
- **Mini Barra de Vida (`CreateMiniHealthBar()`):** Cria filho `HealthBar` em `localPosition = (0, 0.9f, 0)` usando texturas 1×1 geradas por código (`BG` preto `sortOrder=40` escala `(0.9, 0.12, 1)`, `Fill` vermelho `sortOrder=41` escala `(0.85, 0.08, 1)`), mantendo `rotation = Quaternion.identity` no `UpdateHealthBar()` para não espelhar quando o esqueleto vira.

### 6.7 `Assets/_Game/Scripts/DialogueUI.cs`
- **Responsabilidade:** Caixa de diálogo estilo RPG na parte inferior da tela com efeito máquina de escrever, retrato e travamento de movimento do jogador.
- **Singleton:** `DialogueUI.Instance`. Propriedade `IsOpen`.
- **Construção em Runtime (`BuildDialogueUI()`):** Executada no `Start()` se `dialogueBox == null`. Cria/reutiliza `MainCanvas` (`ScreenSpaceOverlay`, `ScaleWithScreenSize`, `1920x1080`) e `EventSystem` (`StandaloneInputModule`).
  - Painel `DialogueBox`: ancorado em baixo-centro `(0.5, 0)`, `anchoredPosition = (0, 35)`, `sizeDelta = (920, 210)`. Usa sprite `Resources.Load<Sprite>("UI/hud_dialogue")` em modo `Sliced` (fallback cor escura `(0.08, 0.1, 0.14, 0.95)`).
  - Retrato (`PortraitBG` 136×136 à esquerda em `x=95` + `Portrait`): usa `portrait` do NPC ou fallback `Resources.Load<Sprite>("UI/NPC")`.
  - Textos com fonte `Resources.Load<Font>("Fonts/GameFont")` (fallback `LegacyRuntime.ttf` / `Arial.ttf`): `NameText` (size 24, Bold, dourado), `RoleText` (size 18, Itálico, azul claro), `MessageText` (size 21, branco), `PromptText` (`"[E] Continuar"`, size 17, Bold, amarelo).
- **Fluxo de Diálogo:**
  - `StartDialogue`: Delay de segurança `nextAllowedInputTime = Time.time + 0.3f`, trava `player.canMove = false`, ativa `dialogueBox` e traz para frente (`SetAsLastSibling()`).
  - `TypeLineRoutine`: Escreve caractere por caractere a cada `0.015s` (~66 chars/s).
  - `Update()`: Aceita `E`, `Space` ou `Mouse0`. Se estiver digitando, completa a linha instantaneamente; senão avança para a próxima linha ou fecha com `CloseDialogue()`, destravando `player.canMove = true` e invocando `onDialogueCompleted`.

### 6.8 `Assets/_Game/Scripts/UIManager.cs`
- **Responsabilidade:** Constrói e atualiza todo o HUD, Quest Tracker, Dica de Controles, Tela de Game Over e Tela de Vitória via código no `Start()`.
- **Singleton:** `UIManager.Instance`.
- **Elementos construídos em `BuildUI()`:**
  1. **`PlayerHUD`** (canto superior esquerdo `pos=(25, -25)`, `280x70`): texto `"Jogador"`, barra horizontal `HealthBarFill` que interpola cor de verde `(0.2, 0.85, 0.3)` para vermelho `(0.9, 0.2, 0.2)`, texto `"HP: {current} / {max}"`.
  2. **`QuestTracker`** (canto superior direito `pos=(-25, -25)`, `300x85`): título `"MISSÃO: ROMANCE DAWN"` + textos dinâmicos por `QuestState`:
     - `NotStarted`: `"Fale com o Prefeito Gordon"` / `"A vila precisa de ajuda!"`
     - `InProgress`: `"Derrotar Esqueletos: {current} / {required}"` / `"Explore a costa e expulse os piratas!"`
     - `CanTurnIn`: `"Invasores Derrotados! (3/3)"` / `"Retorne ao Prefeito Gordon!"`
     - `Completed`: `"Vila dos Moinhos Salva!"` / `"Missao concluida!"`
  3. **`ControlsHint`** (canto inferior esquerdo `pos=(25, 20)`, `480x36`): `"[WASD] Mover  |  [ESPACO / Clique] Atacar  |  [E] Conversar"`.
  4. **`GameOverPanel`** (tela cheia vermelho escuro): `"VOCÊ FOI DERROTADO!"` + `"Pressione [R] para Renascer na Vila"`. No `Update()`, se ativo e pressionar `R`, chama `OnRespawnPressed()` -> `GameManager.Instance.RespawnPlayer()`.
  5. **`VictoryPanel`** (tela cheia verde escuro com caixa `700x320`): título `"Vila dos Moinhos Salva!"`, texto comemorativo e botão `"Continuar Explorando"` que fecha o painel (`CloseVictory()`).

### 6.9 `Assets/_Game/Scripts/FloatingText.cs`
- **Responsabilidade:** Textos flutuantes no mundo (dano, cura, status de quest, morte).
- **Método estático:** `FloatingText.Spawn(string text, Vector3 worldPos, Color color)`.
- **Comportamento:** Cria `GameObject("FloatingText")` em `worldPosition + (Random(-0.2, 0.2), 0.5, 0)`, adiciona `TextMesh` (`fontSize = 24`, `characterSize = 0.08f`, `sortingOrder = 100`), sobe a `1.2f` unidades/s durante `0.9s` com fade-out linear de alpha `1 -> 0` e se autodestrói.

### 6.10 `Assets/_Game/Scripts/DemoInitializer.cs`
- **Responsabilidade:** Script de runtime (`Awake`) e menu de contexto (`[ContextMenu("Criar NPCs e Inimigos na Cena")]`) que garante a existência dos sistemas centrais, `PlayerCombat`, configuração de `NPC_1`, criação dos 3 NPCs extras caso faltem, e criação de 4 inimigos iniciais caso não haja `Inimigos_Mapa` nem nenhum `EnemyAI` na cena.
- **Proteção estática:** `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` reseta `initialized = false` ao entrar no Play Mode.
- **Detalhes importantes de sobrescrita em runtime:**
  - `ConfigureNPC1()` **executa sempre no `Awake()`** quando `NPC_1` existe, **sobrescrevendo** os diálogos de `NPC_1` salvos na cena pelos textos definidos dentro de `DemoInitializer.cs`!
  - `EnsureAdditionalNPCs()` só cria `NPC_GuardaLyra`, `NPC_FerreiroGoran` e `NPC_Maya` se `GameObject.Find(...) == null` (como eles já existem salvos na `SampleScene.unity`, suas posições e diálogos salvos na cena prevalecem).
  - `EnsureEnemies()` retorna imediatamente porque `FindAnyObjectByType<EnemyAI>() != null` na `SampleScene.unity`.

### 6.11 `Assets/_Game/Scripts/Editor/DemoSceneSetup.cs`
- **Responsabilidade:** Script `[InitializeOnLoad]` apenas de Editor.
- **Menus no Unity Editor:**
  - `Ferramentas/Configurar NPCs e Inimigos na Cena` -> `ManualSetup()`
  - `Ferramentas/Regenerar Inimigos no Mapa` -> `CleanAndRegenerate()` (remove `Cenario_Vila`, `Inimigos_Mapa` e os 4 esqueletos individuais, depois repopula a cena inteira e salva).
- **Comportamento automático (`CheckAndSetupScene` via `EditorApplication.delayCall`):**
  - Se o Unity abrir uma cena `Untitled` vazia ao iniciar, abre `Assets/Scenes/SampleScene.unity` automaticamente.
  - Se houver um objeto antigo `Cenario_Vila`, remove-o e salva a cena.
  - Se faltar `NPC_GuardaLyra` ou não houver nem `Inimigos_Mapa` nem `Pirata_Esqueleto_1`, chama `PopulateScene(false)`. Caso contrário, apenas chama `FixExistingNPCHairAlignment()` (alinha `body` e `hair` de `NPC_GuardaLyra`, `NPC_FerreiroGoran`, `NPC_Maya` em `Vector3.zero` e reatribui os sprites base/cabelo).
- **Mapa completo de 23 inimigos em `EnsureMapEnemies()` (grupo `Inimigos_Mapa`):**
  *(Atualmente **NÃO** instanciado em `SampleScene.unity`, mas disponível via menu `Ferramentas > Regenerar Inimigos no Mapa`)*:
  - **Vila (3):** `Pirata_Vila_Norte` `(-4.5, 3.5)`, `Pirata_Vila_Leste` `(6.5, -1.0)`, `Pirata_Vila_Sul` `(-3.5, -4.5)` — HP 40, Dano 15.
  - **Norte (5):** `Pirata_Norte_1` `(-8, 15)`, `Pirata_Norte_2` `(10, 18)`, `Pirata_Norte_3` `(-20, 25)` [HP 45, Dano 16], `Pirata_Norte_4` `(18, 30)` [HP 45, Dano 16], `Capitao_Norte_Boss` `(0, 35)` [HP 70, Dano 22, vel 2.4, Boss scale 1.35].
  - **Sul (5):** `Pirata_Sul_1` `(-10, -15)`, `Pirata_Sul_2` `(12, -18)`, `Pirata_Sul_3` `(-22, -28)` [HP 45, Dano 16], `Pirata_Sul_4` `(20, -30)` [HP 45, Dano 16], `Capitao_Sul_Boss` `(-5, -38)` [HP 65, Dano 20, vel 2.3, Boss scale 1.35].
  - **Leste (5):** `Pirata_Leste_1` `(18, 5)`, `Pirata_Leste_2` `(25, -8)` [HP 45, Dano 16], `Pirata_Leste_3` `(35, 12)` [HP 45, Dano 16], `Pirata_Leste_4` `(42, -15)` [HP 45, Dano 16], `Capitao_Leste_Boss` `(38, 0)` [HP 65, Dano 20, vel 2.4, Boss scale 1.35].
  - **Oeste (5):** `Pirata_Oeste_1` `(-18, 6)`, `Pirata_Oeste_2` `(-26, -6)` [HP 45, Dano 16], `Pirata_Oeste_3` `(-36, 15)` [HP 45, Dano 16], `Pirata_Oeste_4` `(-42, -18)` [HP 45, Dano 16], `Capitao_Oeste_Boss` `(-35, -2)` [HP 65, Dano 20, vel 2.4, Boss scale 1.35].

---

## 7. Animações Configuradas

### 7.1 Jogador (`Assets/_Game/Animations/Actors/Player/Player.controller`)
- **Parâmetro:** `transition` (`Int`, padrão `0`).
- **Estados:**
  - `Base` (estado default, sem `Motion` próprio; atua como hub de transição imediata com `transitionDuration = 0`, `hasExitTime = false`).
  - `idle` (entra quando `transition == 0`; sai para `Base` quando `transition != 0`).
    - Clip `idle.anim` (`10 fps`, `LoopTime = true`, duração `0.9s`, 9 frames) -> usa sprites de `Assets/_Game/Sprites/Charactera/spr_idle_strip9.png` (`PPU = 16`).
  - `walking` (entra quando `transition == 1`; sai para `Base` quando `transition != 1`).
    - Clip `walking.anim` (`10 fps`, `LoopTime = true`, duração `0.8s`, 8 frames) -> usa sprites de `Assets/_Game/Sprites/Charactera/spr_walking_strip8.png` (`PPU = 16`).

### 7.2 Prefeito Gordon (`Assets/_Game/Animations/Actors/NPC_1/NPC_1.controller`)
- **Sem parâmetros.** Único estado default: `IDLE`.
- Clip `IDLE.anim` (`12 fps`, `LoopTime = true`, duração `0.75s`, 9 frames), animando dois caminhos filhos simultaneamente:
  - `path: body` -> `Assets/_Game/Sprites/SUNNYSIDE_WORLD_CHARACTERS_PARTS_V0.3.1/IDLE/base_idle_strip9.png` (`PPU = 16`)
  - `path: hair` -> `Assets/_Game/Sprites/SUNNYSIDE_WORLD_CHARACTERS_PARTS_V0.3.1/IDLE/mophair_idle_strip9.png` (`PPU = 16`)

### 7.3 Esqueletos
- Não usam `Animator`. `EnemyAI.UpdateAnimation()` troca `sr.sprite` manualmente com base no `Time.deltaTime` e `frameRate` configurável por estado (`Idle` 5–6fps, `Walk` 6–8fps, `Attack` 10fps, `Hurt` 10fps, `Dead` 10fps).

---

## 8. Divergências entre Cena Salva, `DemoInitializer.cs` e `DemoSceneSetup.cs`

Um especialista neste projeto precisa saber que há **três versões ligeiramente diferentes** de posições e textos no projeto:

1. **`NPC_1` (Prefeito Gordon) tem seus diálogos sobrescritos em runtime por `DemoInitializer.cs`:**
   - Na cena salva (`SampleScene.unity`), o texto inicial de Gordon fala apenas de *"dezenas/bando de Piratas Esqueletos na costa"* sem mencionar os campos ao norte/sul/leste/oeste.
   - Porém, ao dar Play, `DemoInitializer.Awake()` roda `ConfigureNPC1()` e **sobrescreve** as falas de `NPC_1` com o texto que menciona *"costa norte e planícies do sul"* e *"Fale com a Guarda Lyra na saída norte e com o Ferreiro Goran a leste"*.
2. **Posições dos 3 NPCs secundários (Cena vs Scripts):**
   - `NPC_GuardaLyra`: salva em `(-3, 1.2, 0)` na cena | scripts spawnam em `(-1.8, 2.0, 0)` se não existir.
   - `NPC_FerreiroGoran`: salvo em `(5.5, -4, 0)` na cena | scripts spawnam em `(3.5, -2.5, 0)` se não existir.
   - `NPC_Maya`: salva em `(-5, -3.5, 0)` na cena | scripts spawnam em `(2.5, 1.0, 0)` se não existir.
   - Além disso, `interactionDistance` na cena está `2` para Lyra, Goran e Maya, enquanto nos scripts de spawn está `2.5f`.
3. **Inimigos (4 locais na cena vs 23 no `DemoSceneSetup.cs`):**
   - Atualmente na cena jogável existem apenas os **4 esqueletos próximos à vila** (`Pirata_Esqueleto_1`, `_2`, `_3` e `Capitao_Esqueleto`).
   - Os 23 inimigos distribuídos pelas 5 regiões da ilha (`Inimigos_Mapa`) só serão colocados na cena se o desenvolvedor rodar no menu do Unity: **`Ferramentas > Regenerar Inimigos no Mapa`**.

---

## 9. Diálogos Completos em Jogo (Estado Efetivo ao Dar Play)

### Prefeito Gordon (`NPC_1` — sobrescrito por `DemoInitializer.cs`)
- **NotStarted:**
  1. `"Olá, jovem aventureiro! Que alívio ver alguém corajoso por aqui!"`
  2. `"A Ilha dos Moinhos foi invadida por dezenas de Piratas Esqueletos espalhados por todo o território!"`
  3. `"Eles desembarcaram pela costa norte e pelas planícies do sul saqueando nossas terras."`
  4. `"Fale com a Guarda Lyra na saída norte e com o Ferreiro Goran a leste para se equipar."`
  5. `"Expulse os invasores! Derrote pelo menos 3 Piratas Esqueletos pelo mapa para salvar nossa vila!"`
- **InProgress:**
  1. `"Os piratas esqueletos ainda estão infestando os arredores da ilha!"`
  2. `"Eles patrulham os campos abertos ao norte, sul, leste e oeste."`
  3. `"Derrote pelo menos 3 invasores para começar a restaurar a paz na ilha!"`
- **CanTurnIn:**
  1. `"Pelos deuses dos mares! Você enfrentou e derrotou os piratas!"`
  2. `"Toda a população da Vila dos Moinhos comemora a sua bravura!"`
  3. `"Este é o início da sua grande lenda como guerreiro dos mares!"`
- **Completed:**
  1. `"A vila está segura graças a você!"`
  2. `"Sinta-se à vontade para explorar toda a extensão da ilha e caçar o restante dos piratas!"`

### Guarda Lyra (`NPC_GuardaLyra` — valores salvos em `SampleScene.unity`, `isHealer = true`)
- **NotStarted:** 4 falas (alerta sobre a passagem norte, dica de ataque `[ESPAÇO]` / clique esquerdo, oferta de cura 100% gratuita, orientação de falar com o Prefeito Gordon).
- **InProgress:** 2 falas (dica de combate e aviso `"(Vida Restaurada!)"`).
- **CanTurnIn:** 2 falas (parabeniza e manda relatar ao Prefeito Gordon).
- **Completed:** `"Com defensores como você, nossa vila nunca cairá! Bom trabalho, guerreiro."`

### Ferreiro Goran (`NPC_FerreiroGoran` — valores salvos em `SampleScene.unity`)
- **NotStarted:** 3 falas (apresentação da forja, dica de timing e coragem, ir falar com Prefeito Gordon).
- **InProgress:** 3 falas (dica tática: atacar com `[ESPAÇO]` quando se aproximarem e recuar).
- **CanTurnIn:** 2 falas (elogia os golpes e diz que o Prefeito espera para comemorar).
- **Completed:** `"Essa espada serviu muito bem em suas mãos. Nunca se esqueça da disciplina da forja!"`

### Maya (`NPC_Maya` — valores salvos em `SampleScene.unity`)
- **NotStarted:** 2 falas (medo das criaturas na costa, pede para falar com Prefeito Gordon).
- **InProgress:** 2 falas (alerta sobre emboscadas perto dos arbustos e árvores a oeste).
- **CanTurnIn:** 2 falas (comemora a derrota dos invasores).
- **Completed:** `"Agora posso passear pela costa em paz novamente. Obrigada por tudo!"`

---

## 10. Peculiaridades Técnicas, Limitações Atuais e Assets Disponíveis não Utilizados

Esta seção lista detalhes sutis úteis para manutenção, debugging e expansão futura:

1. **Ataque apenas horizontal (`PlayerCombat.cs`):** `facingDir` só assume `Vector2.right` ou `Vector2.left` baseado em `player.facingRight`. Se o jogador andar estritamente para cima/baixo (`Direction.x == 0`), o golpe continua indo na última direção horizontal usada.
2. **Detecção de inimigos ignora `LayerMask` (`PlayerCombat.cs`):** `enemyLayers` é `0` (`Nothing`) na cena, mas `OverlapCircleAll(attackPos, attackRange)` não recebe o `LayerMask`, e existe um fallback que itera todos os `EnemyAI` da cena por distância.
3. **Knockback do Player pode ser anulado no frame seguinte (`Player.cs`):** `TakeDamage` aplica `rig.AddForce(..., Impulse)`, porém o Player tem `linearDamping = 0` e no `FixedUpdate` executa `rig.MovePosition`, o que pode limitar/sobrescrever o deslocamento do impulso.
4. **Abates antes da missão não contam (`GameManager.cs`):** `OnEnemyKilled` verifica `if (currentQuestState == QuestState.InProgress)`. Se o jogador matar os 4 esqueletos da cena *antes* de falar com o Prefeito Gordon, os inimigos são destruídos (`Destroy(gameObject)`) e não haverá mais esqueletos vivos na cena para completar os 3 abates da missão!
5. **Cura automática sem escolha (`NPC.cs`):** Como `isHealer` roda em `OnDialogueFinished()`, conversar com a Guarda Lyra sempre restaura 100 HP ao fechar o diálogo, inclusive antes de iniciar a missão ou com vida cheia.
6. **Sprites de combate/dano/morte do Player não conectados:** `Assets/_Game/Resources/Sprites/Player/` contém `spr_sword_strip10.png`, `spr_hurt_strip8.png` e `spr_death_strip13.png`, mas não existem clips/transições no `Player.controller` para eles ainda; hoje o ataque usa `LineRenderer` (`SlashEffect`) e dano/morte usam alteração de cor no `SpriteRenderer`.
7. **Sem áudio implementado:** Não há `AudioClip` nem `AudioSource` configurados na cena ou nos scripts (apenas `AudioListener` na `Main Camera`).
8. **Input System legado vs novo:** `DialogueUI` e `UIManager` criam `EventSystem` com `StandaloneInputModule` (módulo legado). Como `activeInputHandler = 2` (*Both*), funciona sem erros, mas se mudar o projeto para *Input System Package (New)* apenas, `Input.GetAxisRaw`/`GetKeyDown` e `StandaloneInputModule` deixarão de funcionar.
9. **Grafia da camada de Tilemap:** O 5º Tilemap sob `Grid` chama-se `Enviroment` (sem o `n`) e possui 0 tiles.
10. **Riqueza de sprites prontos para expansão:** Já estão importados em `Assets/_Game/Sprites/` pacotes completos de **Sunnyside World** para: mineração, corte de árvore com machado, escavação, pesca (`casting`/`reeling`/`caught`), natação, rolamento (`roll`), corrida (`run`), construção com martelo, rega, casas e construções (`Houses_props.png`, `SUNNYSIDE_WORLD_BUILDINGS_V0.01.png`), fumaça de chaminé, partículas de poeira (`DUST_FX`), UI completa (`SUNNYSIDEWORLD_UI_V1.0` com 9-slice, ícones de itens, barras, cursores e balões de expressão) e 8 variações de cabelo/ferramentas em `SUNNYSIDE_WORLD_CHARACTERS_PARTS_V0.3.1`.
