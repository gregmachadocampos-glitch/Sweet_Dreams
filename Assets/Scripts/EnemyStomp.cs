using UnityEngine;

public class EnemyStomp : MonoBehaviour
{
    public float bounceForce = 5f;
    public bool isDead = false; // Evita que se procesen colisiones múltiples mientras se destruye

public void Die()
{
    if (isDead) return;
    isDead = true;

    // DESACTIVACIÓN FULMINANTE:
    // Buscamos todos los colliders (cuerpo y cabeza) y los apagamos YA.
    Collider2D[] allColliders = GetComponentsInChildren<Collider2D>();
    foreach (Collider2D c in allColliders)
    {
        c.enabled = false;
    }

    // Detenemos el movimiento para que no siga avanzando mientras muere
    Rigidbody2D rb = GetComponent<Rigidbody2D>();
    if (rb != null) rb.simulated = false; 

    // Lanzamos animación
    Animator anim = GetComponent<Animator>();
    if (anim != null) anim.SetTrigger("Die");

    Destroy(gameObject, 0.5f);
}
private void OnCollisionEnter2D(Collision2D collision)
{
    // Si ya está muerto o no es el jugador, fuera.
    if (isDead || !collision.gameObject.CompareTag("Player")) return;

    // Si llegamos aquí, es contacto lateral (porque el salto lo capturó el Trigger de la cabeza)
    PlayerController2D player = collision.gameObject.GetComponent<PlayerController2D>();
    if (player != null) {
        player.TakeDamage(1, transform.position);
    }
}
}