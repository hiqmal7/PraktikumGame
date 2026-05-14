using UnityEngine;


public class EnemyAi : MonoBehaviour
{
    public enum EnemyState { Patrol, Chase};
    // Menyimpan variabel
    [Header("References")]
    public Transform Player;


    [Header("Speed Settings")]
    public float patrolSpeed = 3f;
    public float chaseSpeed = 4f;

    [Header("Detection")]
    public float chaseRange = 6f;
    public float patrolChangeTime = 3f;

    [Header("Rotation")]
    public float rotationSpeed = 200f;

    // membuat variabel internal
    private Rigidbody2D rb;
    private Vector2 moveDirection;
    private float patrolTimer;
    private EnemyState currentState;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ChoseRandomDirection();
        ChoseRandomDirection();
    }

    private void Update()
    {
        float distance = Vector2.Distance(transform.position, Player.position);
        switch (currentState)
        {
            case EnemyState.Patrol:
                PatrolState(distance);
                break;

            case EnemyState.Chase:
                ChaseState(distance);
                break;
        }

        RotateToMovement();
            
    }

    private void FixedUpdate()
    {
        float currentSpeed = currentState == EnemyState.Patrol ? patrolSpeed : chaseSpeed;

        rb.linearVelocity = moveDirection * currentSpeed;

        transform.position = new Vector2(transform.position.x, transform.position.y);

    }
     void PatrolState(float distance)
    {
        patrolTimer += Time.deltaTime;
        if(patrolTimer >= patrolChangeTime)
        {
            ChoseRandomDirection();
            patrolTimer = 0f;
        }

        if (distance <= chaseRange)
        {
            currentState = EnemyState.Chase;
        }
    }


    void ChaseState(float distance )
    {
        moveDirection = (Player.position - transform.position).normalized;
        if(distance > chaseRange)
        {
            currentState = EnemyState.Patrol;
            ChoseRandomDirection();

        }
        
    }

    void ChoseRandomDirection()
    {
        float randomX = Random.Range(-1f, 1f);
        float randomY = Random.Range(-1f, 1f);

        moveDirection = new Vector2(randomX, randomY).normalized;

    }

    void RotateToMovement()
    {
        if(moveDirection != Vector2.zero)
        {
            float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;

            angle += 90f;

            Quaternion target = Quaternion.Euler(0f, 0f, angle);

            transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    target,
                    rotationSpeed * Time.deltaTime
                );

        }
    }

     void OnCollisionEnter2D(Collision2D collision)
    {
        if(currentState == EnemyState.Patrol)
        {
            ChoseRandomDirection();
        }
    }

}
