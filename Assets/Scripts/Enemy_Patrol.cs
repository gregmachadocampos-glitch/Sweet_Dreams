using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Puntos de Movimiento")]
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    private Transform currentTarget;
    private Rigidbody2D rb;
    private EnemyStomp stompScript;

   void Start()
{
    rb = GetComponent<Rigidbody2D>();
    stompScript = GetComponent<EnemyStomp>();
    currentTarget = pointB;

    // ESTO HACE QUE LOS PUNTOS SE QUEDEN FIJOS EN EL MAPA 
    // aunque la araña se mueva.
    if (pointA != null) pointA.parent = null;
    if (pointB != null) pointB.parent = null;
    }

    void Update()
    {
        // Si el enemigo está muriendo (usando tu variable isDead), que no se mueva
        if (stompScript != null && stompScript.isDead) 
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Move();
        CheckPoints();
    }

    void Move()
    {
        // Calculamos la dirección hacia el objetivo
        Vector2 direction = (currentTarget.position - transform.position).normalized;
        
        // Movemos el Rigidbody
        rb.linearVelocity = new Vector2(direction.x * speed, rb.linearVelocity.y);

        // Girar el sprite según la dirección
        if (direction.x > 0)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
        else if (direction.x < 0)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
    }

    void CheckPoints()
    {
        // Medimos la distancia horizontal entre el enemigo y el punto
        if (Vector2.Distance(new Vector2(transform.position.x, 0), new Vector2(currentTarget.position.x, 0)) < 0.2f)
        {
            // Cambiamos de objetivo
            if (currentTarget == pointB)
                currentTarget = pointA;
            else
                currentTarget = pointB;
        }
    }
}