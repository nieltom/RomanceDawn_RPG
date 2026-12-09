using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyState
{
    Idle,
    Chase,
    Attack,
    Hurt,
    Dead
}

public class EnemyAI : MonoBehaviour
{
    [Header("Enemy Stats")]
    public string enemyName = "Pirata Esqueleto";
    public int maxHealth = 40;
    public int currentHealth = 40;
    public int attackDamage = 15;
    public float moveSpeed = 2.2f;
    public float detectionRadius = 5.5f;
    public float attackRange = 1.1f;
    public float attackCooldown = 1.4f;

    [Header("State")]
    public EnemyState currentState = EnemyState.Idle;
    public bool isDead = false;

    private Transform playerTransform;
    private Player playerComponent;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Vector2 spawnPoint;
    private float nextAttackTime = 0f;
    private float stateTimer = 0f;
    private Vector2 wanderTarget;

    // Barra de vida acima do inimigo
    private GameObject healthBarObj;
    private Transform healthBarFill;

    // Quadros de animacao por sprite
    [Header("Sprite Animations")]
    public Sprite[] idleFrames;
    public Sprite[] walkFrames;
    public Sprite[] attackFrames;
    public Sprite[] hurtFrames;
    public Sprite[] deathFrames;

    private Sprite[] currentAnimationFrames;
    private float frameTimer = 0f;
    private int currentFrameIndex = 0;
    private float frameRate = 8f;
    private bool loopAnimation = true;
    private Color originalColor = Color.white;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;

        spawnPoint = transform.position;
        wanderTarget = spawnPoint;
        currentHealth = maxHealth;

        FindPlayer();
        LoadSpritesIfEmpty();
        CreateMiniHealthBar();
        SetAnimation(idleFrames, 6f, true);
    }

    private void FindPlayer()
    {
        Player p = FindAnyObjectByType<Player>();
        if (p != null)
        {
            playerComponent = p;
            playerTransform = p.transform;
        }
    }

    private void LoadSpritesIfEmpty()
    {
        if (idleFrames == null || idleFrames.Length == 0)
        {
            idleFrames = Resources.LoadAll<Sprite>("Sprites/Skeleton/skeleton_idle_strip6");
        }
        if (walkFrames == null || walkFrames.Length == 0)
        {
            walkFrames = Resources.LoadAll<Sprite>("Sprites/Skeleton/skeleton_walk_strip8");
        }
        if (attackFrames == null || attackFrames.Length == 0)
        {
            attackFrames = Resources.LoadAll<Sprite>("Sprites/Skeleton/skeleton_attack_strip7");
        }
        if (hurtFrames == null || hurtFrames.Length == 0)
        {
            hurtFrames = Resources.LoadAll<Sprite>("Sprites/Skeleton/skeleton_hurt_strip7");
        }
        if (deathFrames == null || deathFrames.Length == 0)
        {
            deathFrames = Resources.LoadAll<Sprite>("Sprites/Skeleton/skeleton_death_strip10");
        }
    }

    private void Update()
    {
        if (isDead)
        {
            UpdateAnimation();
            return;
        }

        if (playerTransform == null || playerComponent == null)
        {
            FindPlayer();
            if (playerTransform == null) return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        switch (currentState)
        {
            case EnemyState.Idle:
                HandleIdleState(distanceToPlayer);
                break;
            case EnemyState.Chase:
                HandleChaseState(distanceToPlayer);
                break;
            case EnemyState.Attack:
                // Tratado na corrotina de ataque
                break;
            case EnemyState.Hurt:
                // Tratado na corrotina de dano
                break;
        }

        UpdateAnimation();
        UpdateHealthBar();
    }

    private void HandleIdleState(float distanceToPlayer)
    {
        if (distanceToPlayer <= detectionRadius && !playerComponent.isDead)
        {
            currentState = EnemyState.Chase;
            SetAnimation(walkFrames, 8f, true);
            return;
        }

        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f)
        {
            stateTimer = Random.Range(2f, 4f);
            if (Random.value > 0.5f)
            {
                wanderTarget = spawnPoint + Random.insideUnitCircle * 2f;
                SetAnimation(walkFrames, 6f, true);
            }
            else
            {
                wanderTarget = transform.position;
                SetAnimation(idleFrames, 5f, true);
            }
        }

        if (Vector2.Distance(transform.position, wanderTarget) > 0.1f)
        {
            Vector2 moveDir = (wanderTarget - (Vector2)transform.position).normalized;
            FlipSprite(moveDir.x);
            if (rb != null)
            {
                rb.MovePosition(rb.position + moveDir * (moveSpeed * 0.5f) * Time.deltaTime);
            }
        }
        else
        {
            if (currentAnimationFrames != idleFrames)
            {
                SetAnimation(idleFrames, 5f, true);
            }
        }
    }

    private void HandleChaseState(float distanceToPlayer)
    {
        if (playerComponent.isDead || distanceToPlayer > detectionRadius * 1.5f)
        {
            currentState = EnemyState.Idle;
            SetAnimation(idleFrames, 5f, true);
            return;
        }

        if (distanceToPlayer <= attackRange)
        {
            if (Time.time >= nextAttackTime)
            {
                StartCoroutine(PerformAttackRoutine());
            }
            else
            {
                SetAnimation(idleFrames, 5f, true);
            }
            return;
        }

        Vector2 chaseDir = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
        FlipSprite(chaseDir.x);

        if (currentAnimationFrames != walkFrames)
        {
            SetAnimation(walkFrames, 8f, true);
        }

        if (rb != null)
        {
            rb.MovePosition(rb.position + chaseDir * moveSpeed * Time.deltaTime);
        }
    }

    private IEnumerator PerformAttackRoutine()
    {
        currentState = EnemyState.Attack;
        nextAttackTime = Time.time + attackCooldown;

        Vector2 attackDir = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
        FlipSprite(attackDir.x);

        SetAnimation(attackFrames, 10f, false);

        // Pequena pausa antes de aplicar o dano
        yield return new WaitForSeconds(0.35f);

        if (!isDead && playerComponent != null && !playerComponent.isDead)
        {
            float dist = Vector2.Distance(transform.position, playerTransform.position);
            if (dist <= attackRange * 1.3f)
            {
                Vector2 knockback = (playerTransform.position - transform.position).normalized;
                playerComponent.TakeDamage(attackDamage, knockback);
            }
        }

        yield return new WaitForSeconds(0.35f);

        if (!isDead)
        {
            currentState = EnemyState.Chase;
            SetAnimation(idleFrames, 6f, true);
        }
    }

    public void TakeDamage(int damage, Vector2 knockback)
    {
        if (isDead) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        FloatingText.Spawn($"-{damage}", transform.position + Vector3.up * 0.8f, Color.yellow);

        if (rb != null && knockback.sqrMagnitude > 0.01f)
        {
            rb.AddForce(knockback.normalized * 4f, ForceMode2D.Impulse);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(HurtRoutine());
        }
    }

    private IEnumerator HurtRoutine()
    {
        if (currentState != EnemyState.Attack)
        {
            currentState = EnemyState.Hurt;
            SetAnimation(hurtFrames, 10f, false);
        }

        if (sr != null)
        {
            sr.color = new Color(1f, 0.2f, 0.2f, 1f);
        }

        yield return new WaitForSeconds(0.2f);

        if (sr != null)
        {
            sr.color = originalColor;
        }

        yield return new WaitForSeconds(0.15f);

        if (!isDead)
        {
            currentState = EnemyState.Chase;
            SetAnimation(idleFrames, 6f, true);
        }
    }

    private void Die()
    {
        isDead = true;
        currentState = EnemyState.Dead;

        if (healthBarObj != null) Destroy(healthBarObj);

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        if (rb != null) rb.linearVelocity = Vector2.zero;

        SetAnimation(deathFrames, 10f, false);
        FloatingText.Spawn("DERROTADO!", transform.position + Vector3.up * 1.2f, Color.green);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnEnemyKilled(this);
        }

        StartCoroutine(DeathFadeRoutine());
    }

    private IEnumerator DeathFadeRoutine()
    {
        yield return new WaitForSeconds(1.2f);

        if (sr != null)
        {
            float elapsed = 0f;
            Color c = sr.color;
            while (elapsed < 0.6f)
            {
                elapsed += Time.deltaTime;
                c.a = Mathf.Lerp(1f, 0f, elapsed / 0.6f);
                sr.color = c;
                yield return null;
            }
        }

        Destroy(gameObject);
    }

    private void FlipSprite(float dirX)
    {
        if (dirX > 0.05f)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
        else if (dirX < -0.05f)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
    }

    private void SetAnimation(Sprite[] frames, float fps, bool loop)
    {
        if (frames == null || frames.Length == 0) return;
        currentAnimationFrames = frames;
        frameRate = fps;
        loopAnimation = loop;
        currentFrameIndex = 0;
        frameTimer = 0f;
        if (sr != null && currentAnimationFrames.Length > 0)
        {
            sr.sprite = currentAnimationFrames[0];
        }
    }

    private void UpdateAnimation()
    {
        if (currentAnimationFrames == null || currentAnimationFrames.Length == 0 || sr == null) return;

        frameTimer += Time.deltaTime;
        if (frameTimer >= (1f / frameRate))
        {
            frameTimer = 0f;
            currentFrameIndex++;

            if (currentFrameIndex >= currentAnimationFrames.Length)
            {
                if (loopAnimation)
                {
                    currentFrameIndex = 0;
                }
                else
                {
                    currentFrameIndex = currentAnimationFrames.Length - 1;
                }
            }

            sr.sprite = currentAnimationFrames[currentFrameIndex];
        }
    }

    private void CreateMiniHealthBar()
    {
        healthBarObj = new GameObject("HealthBar");
        healthBarObj.transform.SetParent(transform);
        healthBarObj.transform.localPosition = new Vector3(0, 0.9f, 0);

        // Fundo da barra
        GameObject bg = new GameObject("BG");
        bg.transform.SetParent(healthBarObj.transform);
        bg.transform.localPosition = Vector3.zero;
        SpriteRenderer bgSr = bg.AddComponent<SpriteRenderer>();
        bgSr.sprite = CreatePixelSprite(Color.black);
        bgSr.sortingOrder = 40;
        bg.transform.localScale = new Vector3(0.9f, 0.12f, 1f);

        // Preenchimento
        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(healthBarObj.transform);
        fill.transform.localPosition = new Vector3(0, 0, -0.01f);
        SpriteRenderer fillSr = fill.AddComponent<SpriteRenderer>();
        fillSr.sprite = CreatePixelSprite(new Color(0.9f, 0.2f, 0.2f));
        fillSr.sortingOrder = 41;
        fill.transform.localScale = new Vector3(0.85f, 0.08f, 1f);
        healthBarFill = fill.transform;
    }

    private void UpdateHealthBar()
    {
        if (healthBarFill != null && maxHealth > 0)
        {
            float pct = Mathf.Clamp01((float)currentHealth / maxHealth);
            healthBarFill.localScale = new Vector3(0.85f * pct, 0.08f, 1f);
            
            // Mantem a barra reta mesmo quando o inimigo vira de lado
            if (healthBarObj != null)
            {
                healthBarObj.transform.rotation = Quaternion.identity;
            }
        }
    }

    private Sprite CreatePixelSprite(Color col)
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, col);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}

