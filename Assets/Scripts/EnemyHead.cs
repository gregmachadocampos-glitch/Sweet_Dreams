using UnityEngine;

public class EnemyHead : MonoBehaviour
{
    public EnemyStomp mainScript; // Arrastra aquí al padre

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            // Aplicamos el rebote
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, mainScript.bounceForce);
            
            // Le decimos al padre que muera
            mainScript.Die();
        }
    }
}
