using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class ChickenMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 0.7f;
    public BoxCollider2D walkBounds;
    public float edgePadding = 0.2f;

    [Header("Timing Settings")]
    public float minIdleTime = 1f;
    public float maxIdleTime = 4f;
    public float maxWalkTime = 5f;

    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 targetPosition;
    private Vector2 direction;

    private bool isWalking;
    private string currentAnimation = "";

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (walkBounds == null)
        {
            Debug.LogError("Chicken walk bounds not assigned!");
            enabled = false;
            return;
        }

        StartCoroutine(Wander());
    }

    private void FixedUpdate()
    {
        if (isWalking)
        {
            Vector2 difference = targetPosition - rb.position;

            direction = difference.normalized;

            rb.linearVelocity = Vector2.ClampMagnitude(
                difference / Time.fixedDeltaTime,
                moveSpeed
            );
        }
        else
        {
            direction = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
        }

        UpdateAnimation();
    }

    private IEnumerator Wander()
    {
        while (true)
        {
            targetPosition = GetRandomPosition();
            isWalking = true;

            float walkTimer = 0f;

            // Walk until destination is reached or timeout
            while (Vector2.Distance(
                rb.position, targetPosition) > 0.05f
                && walkTimer < maxWalkTime)
            {
                walkTimer += Time.deltaTime;
                yield return null;
            }

            isWalking = false;

            // Rest before choosing another destination
            yield return new WaitForSeconds(
                Random.Range(minIdleTime, maxIdleTime)
            );
        }
    }

    private Vector2 GetRandomPosition()
    {
        Bounds bounds = walkBounds.bounds;

        float paddingX = Mathf.Min(
            edgePadding, bounds.extents.x
        );

        float paddingY = Mathf.Min(
            edgePadding, bounds.extents.y
        );

        float x = Random.Range(
            bounds.min.x + paddingX,
            bounds.max.x - paddingX
        );

        float y = Random.Range(
            bounds.min.y + paddingY,
            bounds.max.y - paddingY
        );

        return new Vector2(x, y);
    }

    private void UpdateAnimation()
    {
        if (direction == Vector2.zero)
        {
            animator.speed = 0f;
            return;
        }

        animator.speed = 1f;

        string nextAnimation;

        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            nextAnimation = direction.x > 0
                ? "Chicken Walk Right"
                : "Chicken Walk Left";
        }
        else
        {
            nextAnimation = direction.y > 0
                ? "Chicken Walk Up"
                : "Chicken Walk Down";
        }

        if (currentAnimation != nextAnimation)
        {
            animator.Play(nextAnimation);
            currentAnimation = nextAnimation;
        }
    }
}