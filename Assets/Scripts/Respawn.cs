using UnityEngine;
using System.Collections;
public class PlayerRespawn : MonoBehaviour
{
    public Vector2 respawnPoint;
    public int maxLife;
    private int currentLife;

    private void Start()
    {
        // Inicializa la vida actual al valor máximo al iniciar
        currentLife = maxLife;
    }

    public void TakeDamage(int damage)
    {
        currentLife -= damage;
        if (currentLife <= 0)
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        transform.position = respawnPoint;
        currentLife = maxLife;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Aquí puedes agregar lógica para detectar colisiones y aplicar daño o respawn
    }
}
