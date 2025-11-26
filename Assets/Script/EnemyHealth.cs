using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 50;
    public int currentHealth;

    [Header("Effects")]
    public ParticleSystem deathEffect;
    public GameObject hitEffect;

    private Animator animator;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        // Play hit animation
        if (animator != null)
        {
            animator.SetTrigger("Hit");
        }

        // Show hit effect
        if (hitEffect != null)
        {
            Instantiate(hitEffect, transform.position, Quaternion.identity);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        // Play death animation
        if (animator != null)
        {
            animator.SetBool("isDead", true);
        }

        // Play death effect
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }

        // Disable enemy components
        GetComponent<Collider2D>().enabled = false;
        
        var movement = GetComponent<EnemyMovement>();
        if (movement != null)
        {
            movement.enabled = false;
        }

        var attack = GetComponent<EnemyAttack>();
        if (attack != null)
        {
            attack.enabled = false;
        }

        // Destroy enemy after delay
        Destroy(gameObject, 2f);
    }
}
