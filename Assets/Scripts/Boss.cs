using UnityEngine;

public class Boss : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;
    public float patrolDistance = 5f;

    [Header("Detection")]
    public float attackRange = 2.5f;

    [Header("Attack")]
    public float attackCooldown = 2f;

    private Transform player;
    private Vector3 startPosition;
    private bool movingRight = true;
    private float lastAttackTime;

    private Animator animator;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            player = p.transform;

        startPosition = transform.position;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        Patrol();

        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            Attack();
        }
    }

    void Patrol()
    {
        Vector2 dir = movingRight ? Vector2.right : Vector2.left;
        transform.Translate(dir * moveSpeed * Time.deltaTime);

        if (transform.position.x >= startPosition.x + patrolDistance)
            movingRight = false;

        if (transform.position.x <= startPosition.x - patrolDistance)
            movingRight = true;

        FaceDirection(dir.x);
    }

    void Attack()
    {
        FacePlayer();

        if (Time.time >= lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time;

            if (animator != null)
                animator.SetTrigger("Attacking");
        }
    }

    void FacePlayer()
    {
        if (player == null) return;

        float dir = player.position.x - transform.position.x;
        FaceDirection(dir);
    }

    void FaceDirection(float directionX)
    {
        Vector3 scale = transform.localScale;

        if (directionX > 0)
            scale.x = Mathf.Abs(scale.x);
        else if (directionX < 0)
            scale.x = -Mathf.Abs(scale.x);

        transform.localScale = scale;
    }
}