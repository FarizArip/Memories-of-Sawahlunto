
using UnityEngine;

public class GuardPatrol : MonoBehaviour
{
    [Header("Patrol Settings")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float patrolSpeed = 2f;

    [Header("Waypoint Waiting")]
    [SerializeField] private float waitTimeAtPoint = 1f;

    private bool isWaitingAtPoint;
    private float waitTimer;
    private int currentPointIndex = 0;
    private int direction = 1;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Vector3 startPosition;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponent<Animator>();
        startPosition = transform.position;
    }
    
    private void Update()
    {
        if (patrolPoints == null || patrolPoints.Length < 2)
            return;

        if (isWaitingAtPoint)
        {
            animator.SetBool("IsMoving", false);

            waitTimer -= Time.deltaTime;

            if (waitTimer <= 0f)
            {
                isWaitingAtPoint = false;
                MoveToNextPatrolPoint();
            }

            return;
        }

        MoveToNextPoint();
    }

    private void MoveToNextPoint()
    {
        Transform targetPoint = patrolPoints[currentPointIndex];

        bool isMoving = Vector2.Distance(
            transform.position,
            targetPoint.position
        ) > 0.01f;

        animator.SetBool("IsMoving", isMoving);

        float directionX = targetPoint.position.x - transform.position.x;

        if (directionX > 0.01f)
        {
            spriteRenderer.flipX = false;
        }
        else if (directionX < -0.01f)
        {
            spriteRenderer.flipX = true;
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPoint.position,
            patrolSpeed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, targetPoint.position) < 0.01f)
        {
            transform.position = targetPoint.position;

            isWaitingAtPoint = true;
            waitTimer = waitTimeAtPoint;

            animator.SetBool("IsMoving", false);
        }
    }

    private void MoveToNextPatrolPoint()
    {
        currentPointIndex += direction;

        if (currentPointIndex >= patrolPoints.Length)
        {
            direction = -1;
            currentPointIndex = patrolPoints.Length - 2;
        }
        else if (currentPointIndex < 0)
        {
            direction = 1;
            currentPointIndex = 1;
        }
    }

    public void ResetPatrol()
    {
        transform.position = startPosition;

        currentPointIndex = 0;
        direction = 1;

        isWaitingAtPoint = false;
        waitTimer = 0f;

        animator.SetBool("IsMoving", false);

        if (patrolPoints != null && patrolPoints.Length > 1)
        {
            float directionX =
                patrolPoints[1].position.x - transform.position.x;

            if (directionX > 0.01f)
            {
                spriteRenderer.flipX = false;
            }
            else if (directionX < -0.01f)
            {
                spriteRenderer.flipX = true;
            }
        }
    }
}
