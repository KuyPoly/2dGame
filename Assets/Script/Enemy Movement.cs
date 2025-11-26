using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 3f;
    public float detectionRange = 8f;
    public float attackRange = 1.5f;
    public float stopDistance = 1.2f;

    [Header("References")]
    public Transform player; // Drag player here in Inspector
    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private float distanceToPlayer;

    void Start()
    {
        // Find the player by tag if not assigned
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (player == null) return;

        // Calculate distance to player
        distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Check if player is in detection range
        if (distanceToPlayer <= detectionRange)
        {
            if (distanceToPlayer <= attackRange)
            {
                // Attack
                AttackPlayer();
            }
            else if (distanceToPlayer > stopDistance)
            {
                // Chase player
                ChasePlayer();
            }
            else
            {
                // Stop and idle
                StopMoving();
            }
        }
        else
        {
            // Player too far, stay idle
            StopMoving();
        }
    }

    void ChasePlayer()
    {
        // Set running animation
        if (animator != null)
        {
            animator.SetBool("isRunning", true);
            animator.SetBool("isAttacking", false);
        }

        // Move towards player
        Vector2 direction = (player.position - transform.position).normalized;
        transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);

        // Flip sprite based on direction
        if (spriteRenderer != null)
        {
            if (direction.x < 0)
                spriteRenderer.flipX = true;
            else if (direction.x > 0)
                spriteRenderer.flipX = false;
        }
    }

    void AttackPlayer()
    {
        // Set attack animation
        if (animator != null)
        {
            animator.SetBool("isRunning", false);
            animator.SetBool("isAttacking", true);
        }

        // Face the player
        if (spriteRenderer != null)
        {
            if (player.position.x < transform.position.x)
                spriteRenderer.flipX = true;
            else
                spriteRenderer.flipX = false;
        }
    }

    void StopMoving()
    {
        // Set idle animation
        if (animator != null)
        {
            animator.SetBool("isRunning", false);
            animator.SetBool("isAttacking", false);
        }
    }

    // Visualize detection ranges in editor
    void OnDrawGizmosSelected()
    {
        // Detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Attack range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

    void OnEnable() => PlayerAttack.OnPlayerAttack += HandlePlayerAttack;
    void OnDisable() => PlayerAttack.OnPlayerAttack -= HandlePlayerAttack;

    private void HandlePlayerAttack(Vector2 pos, float range)
    {
        float dist = Vector2.Distance(transform.position, pos);
        if (dist <= range)
        {
            // Example reaction: play hurt animation or set isAttacking to true briefly
            if (animator != null) animator.SetTrigger("Hit");
            StartCoroutine(TemporaryReaction());
        }
    }

    private IEnumerator TemporaryReaction()
    {
        // Just a placeholder, implement reaction logic here
        yield return new WaitForSeconds(0.2f);
    }
}
