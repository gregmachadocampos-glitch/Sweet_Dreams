using UnityEngine;
using System.Collections;

public class PlayerController2D : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;
    private float moveInput;

    [Header("Vidas (Corazones)")]
    public int maxHearts = 3;
    public int currentHearts;

    [Header("Daño")]
    public float knockbackForce = 6f;
    public float hurtTime = 0.3f;
    public float invincibilityTime = 1f;

    private bool isHurt;
    private bool isInvincible;

    [Header("Respawn")]
    public Vector2 respawnPoint;

    [Header("Caída del mapa")]
    public float deathY = -10f;
    public bool instantDeath = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        currentHearts = maxHearts;
        respawnPoint = transform.position;

        UIHearts.instance.UpdateHearts(currentHearts);
    }

    private void GetV()
    {
        anim.SetTrigger("Jump");
    }

    void Update()
    {
        // ───── CAÍDA DEL MAPA ─────
        if (transform.position.y <= deathY)
        {
            HandleFall();
            return;
        }

        if (isHurt) return;

        // Movimiento horizontal
        moveInput = Input.GetAxisRaw("Horizontal");
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : moveSpeed;
        rb.linearVelocity = new Vector2(moveInput * currentSpeed, rb.linearVelocity.y);

        // Voltear sprite
        if (moveInput > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0)
            transform.localScale = new Vector3(-1, 1, 1);

        // Ground check
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        // Saltar
        if (Input.GetKeyDown(KeyCode.Space)&& isGrounded) 
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            GetV();
        }

        // Animaciones
        anim.SetFloat("Speed", Mathf.Abs(moveInput));
        anim.SetBool("IsGrounded", isGrounded);
    }

    // ───── DAÑO ─────
public void TakeDamage(int damage, Vector2 damageSourcePosition)
{
    // Si el jugador está subiendo con fuerza (acaba de rebotar en un enemigo)
    // O si está cayendo, ignoramos el daño.
    if (rb.linearVelocity.y > 1f || rb.linearVelocity.y < -0.1f) 
    {
        return; 
    }

    if (isInvincible || isHurt) return;

    currentHearts -= damage;
    UIHearts.instance.UpdateHearts(currentHearts);

    anim.SetTrigger("Hit");

    // Knockback
    Vector2 knockDirection = (transform.position - (Vector3)damageSourcePosition).normalized;
    rb.linearVelocity = Vector2.zero;
    rb.AddForce(knockDirection * knockbackForce, ForceMode2D.Impulse);

    if (currentHearts <= 0)
    {
        Die();
    }
    else
    {
        StartCoroutine(InvincibilityCoroutine());
    }
}

    IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;
        isHurt = true;

        yield return new WaitForSeconds(hurtTime);
        isHurt = false;

        yield return new WaitForSeconds(invincibilityTime);
        isInvincible = false;
    }

    // ───── MUERTE ─────
    void Die()
    {
        // Evitamos que muera varias veces si el trigger se activa de nuevo
        if (!isHurt)
        {
             StartCoroutine(DieCoroutine());
        }
    }

    IEnumerator DieCoroutine()
    {
        isHurt = true;
        isInvincible = true; // No queremos recibir más daño
        rb.linearVelocity = Vector2.zero;
        
        anim.SetTrigger("Die");

        // Espera el tiempo de la animación actual
        // Nota: Si la animación es muy corta, puedes poner un tiempo fijo: yield return new WaitForSeconds(1.5f);
        yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length + 1.5f);

        Respawn();
    }

    // ───── RESPAWN ─────
    void Respawn()
    {
        transform.position = respawnPoint;
        rb.linearVelocity = Vector2.zero;

        currentHearts = maxHearts;
        UIHearts.instance.UpdateHearts(currentHearts);
        
        // Resetear estados
        isHurt = false;
        isInvincible = false;
        anim.Play("Idle"); // Forzamos el regreso al estado de reposo
    }

    // ───── CAÍDA ─────
    void HandleFall()
    {
        if (instantDeath)
        {
            Die();
        }
        else
        {
            Respawn();
        }
    }

    // ───── CHECKPOINT ─────
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Checkpoint"))
        {
            respawnPoint = collision.transform.position;
        }
    }

    // ───── GIZMOS ─────
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}