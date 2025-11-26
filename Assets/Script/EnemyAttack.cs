using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public int damageAmount = 10;
    public float attackCooldown = 1.5f;

    private float lastAttackTime = 0f;

    void OnCollisionStay2D(Collision2D collision)
    {
        // Check if colliding with player
        if (collision.gameObject.CompareTag("Player"))
        {
            // Check if enough time has passed since last attack
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                // Deal damage to player
                PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damageAmount);
                    lastAttackTime = Time.time;
                }
            }
        }
    }
}
