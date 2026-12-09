using System.Collections;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackRate = 2.5f;
    public int attackDamage = 20;
    public float attackRange = 1.2f;
    public float attackOffset = 0.8f;
    public LayerMask enemyLayers;

    private float nextAttackTime = 0f;
    private Player player;
    private GameObject slashVisual;

    private void Start()
    {
        player = GetComponent<Player>();
        CreateSlashVisual();
    }

    private void Update()
    {
        if (player != null && (player.isDead || !player.canMove)) return;

        if (Time.time >= nextAttackTime)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.J))
            {
                Attack();
                nextAttackTime = Time.time + (1f / attackRate);
            }
        }
    }

    private void Attack()
    {
        Vector2 facingDir = player != null && player.facingRight ? Vector2.right : Vector2.left;
        Vector2 attackPos = (Vector2)transform.position + facingDir * attackOffset;

        StartCoroutine(ShowSlashEffect(attackPos, facingDir));

        // Verifica colisao com inimigos na area do golpe
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(attackPos, attackRange);
        bool hitAny = false;

        foreach (Collider2D hit in hitColliders)
        {
            if (hit.gameObject == gameObject) continue;

            EnemyAI enemy = hit.GetComponent<EnemyAI>() ?? hit.GetComponentInParent<EnemyAI>();
            if (enemy != null && !enemy.isDead)
            {
                Vector2 knockback = (enemy.transform.position - transform.position).normalized;
                enemy.TakeDamage(attackDamage, knockback);
                hitAny = true;
            }
        }

        // Fallback por distancia caso o colisor nao tenha sido detectado
        if (!hitAny)
        {
            EnemyAI[] allEnemies = FindObjectsByType<EnemyAI>(FindObjectsSortMode.None);
            foreach (EnemyAI enemy in allEnemies)
            {
                if (enemy == null || enemy.isDead) continue;
                float dist = Vector2.Distance(attackPos, enemy.transform.position);
                if (dist <= attackRange)
                {
                    Vector2 knockback = (enemy.transform.position - transform.position).normalized;
                    enemy.TakeDamage(attackDamage, knockback);
                    hitAny = true;
                }
            }
        }
    }

    private void CreateSlashVisual()
    {
        slashVisual = new GameObject("SlashEffect");
        slashVisual.transform.SetParent(transform);
        slashVisual.transform.localPosition = Vector3.zero;

        LineRenderer lr = slashVisual.AddComponent<LineRenderer>();
        lr.positionCount = 6;
        lr.startWidth = 0.25f;
        lr.endWidth = 0.05f;
        Shader s = Shader.Find("Sprites/Default");
        if (s == null) s = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (s == null) s = Shader.Find("Unlit/Color");
        if (s != null) lr.material = new Material(s);
        lr.startColor = new Color(1f, 1f, 0.8f, 0.9f);
        lr.endColor = new Color(0.2f, 0.8f, 1f, 0.0f);
        lr.sortingOrder = 50;
        lr.useWorldSpace = true;
        lr.enabled = false;
    }

    private IEnumerator ShowSlashEffect(Vector2 center, Vector2 dir)
    {
        if (slashVisual == null) yield break;
        LineRenderer lr = slashVisual.GetComponent<LineRenderer>();
        if (lr == null) yield break;

        lr.enabled = true;
        float baseAngle = Mathf.Atan2(dir.y, dir.x);
        float radius = attackRange * 0.9f;

        float duration = 0.12f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;
            float currentStartAngle = baseAngle - Mathf.PI * 0.35f + (Mathf.PI * 0.7f * progress);

            for (int i = 0; i < 6; i++)
            {
                float a = currentStartAngle + (i * 0.15f);
                Vector3 pos = (Vector3)center + new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0);
                lr.SetPosition(i, pos);
            }

            yield return null;
        }

        lr.enabled = false;
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 facingDir = player != null && player.facingRight ? Vector2.right : Vector2.left;
        Vector2 attackPos = (Vector2)transform.position + facingDir * attackOffset;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPos, attackRange);
    }
}
