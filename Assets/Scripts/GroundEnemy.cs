using UnityEngine;

public class GroundEnemy : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 2f;
    public Transform pointA;
    public Transform pointB;

    [Header("Detección del jugador")]
    public float detectionRange = 5f;
    public LayerMask playerLayer;

    [Header("Daño")]
    public int damage = 1;

    private Transform player;
    private Vector3 currentTarget;
    private bool chasingPlayer = false;

    void Start()
    {
        currentTarget = pointB.position;

        // Buscar automáticamente al jugador por tag
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            player = p.transform;
    }
void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Si el jugador está dentro del rango → perseguir
        if (distanceToPlayer <= detectionRange)
        {
            chasingPlayer = true;
            MoveTowards(player.position);
        }
        else
        {
            // Si no está en rango → patrullar
            if (chasingPlayer)
            {
                // Si acaba de salir del rango, volver a patrulla
                chasingPlayer = false;
                currentTarget = GetClosestPoint();
            }

            Patrol();
        }
    }

    void Patrol()
    {
        MoveTowards(currentTarget);

        if (Vector2.Distance(transform.position, currentTarget) < 0.1f)
        {
            currentTarget = currentTarget == pointA.position ? pointB.position : pointA.position;
        }
    }

    void MoveTowards(Vector3 target)
    {
        Vector3 direction = (target - transform.position).normalized;

        transform.position += new Vector3(direction.x, 0, 0) * moveSpeed * Time.deltaTime;

        // Girar sprite
        if (direction.x > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (direction.x < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }

    Vector3 GetClosestPoint()
    {
        float distA = Vector2.Distance(transform.position, pointA.position);
        float distB = Vector2.Distance(transform.position, pointB.position);

        return distA < distB ? pointA.position : pointB.position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController2D playerScript = collision.gameObject.GetComponent<PlayerController2D>();
            if (playerScript != null)
            {
                playerScript.TakeDamage(damage, transform.position);
            }
        }
    }
}