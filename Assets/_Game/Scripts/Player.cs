using System;
using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public Rigidbody2D rig;
    private Vector2 _direction;
    public bool canMove = true;
    public bool facingRight = true;

    [Header("Health & Combat")]
    public int maxHealth = 100;
    public int currentHealth = 100;
    public bool isDead = false;
    public bool isInvulnerable = false;
    public float invulnerabilityDuration = 0.5f;

    public event Action<int, int> OnHealthChanged;

    private SpriteRenderer spriteRenderer;
    private Color originalColor = Color.white;

    public Vector2 Direction
    {
        get { return _direction; }
        set { _direction = value; }
    }

    private void Start()
    {
        rig = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Update()
    {
        if (isDead || !canMove)
        {
            _direction = Vector2.zero;
            return;
        }

        _direction = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        if (_direction.x > 0.05f)
        {
            facingRight = true;
        }
        else if (_direction.x < -0.05f)
        {
            facingRight = false;
        }
    }

    private void FixedUpdate()
    {
        if (isDead || !canMove)
        {
            if (rig != null) rig.linearVelocity = Vector2.zero;
            return;
        }

        if (rig != null)
        {
            rig.MovePosition(rig.position + _direction * speed * Time.fixedDeltaTime);
        }
    }

    public void TakeDamage(int damage, Vector2 knockbackDirection)
    {
        if (isDead || isInvulnerable) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        FloatingText.Spawn($"-{damage}", transform.position + Vector3.up * 0.8f, Color.red);

        if (rig != null && knockbackDirection.sqrMagnitude > 0.01f)
        {
            rig.AddForce(knockbackDirection.normalized * 5f, ForceMode2D.Impulse);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(DamageFeedbackRoutine());
        }
    }

    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        FloatingText.Spawn($"+{amount} HP", transform.position + Vector3.up * 0.8f, Color.green);
    }

    private IEnumerator DamageFeedbackRoutine()
    {
        isInvulnerable = true;
        if (spriteRenderer != null)
        {
            for (int i = 0; i < 3; i++)
            {
                spriteRenderer.color = new Color(1f, 0.3f, 0.3f, 0.7f);
                yield return new WaitForSeconds(invulnerabilityDuration / 6f);
                spriteRenderer.color = originalColor;
                yield return new WaitForSeconds(invulnerabilityDuration / 6f);
            }
        }
        else
        {
            yield return new WaitForSeconds(invulnerabilityDuration);
        }
        isInvulnerable = false;
    }

    private void Die()
    {
        isDead = true;
        canMove = false;
        _direction = Vector2.zero;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(0.5f, 0.5f, 0.5f, 0.8f);
        }
        FloatingText.Spawn("DERROTADO!", transform.position + Vector3.up, Color.red);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerPlayerDeath();
        }
    }

    public void Respawn(Vector2 spawnPosition)
    {
        isDead = false;
        canMove = true;
        currentHealth = maxHealth;
        transform.position = spawnPosition;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        FloatingText.Spawn("Renasceu!", transform.position + Vector3.up, Color.cyan);
    }
}
