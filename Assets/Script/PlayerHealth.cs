using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("UI")]
    public TextMeshProUGUI healthText;

    [Header("Death Settings")]
    public bool isDead = false;

    private Animator animator;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);
        
        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // Play hurt animation if you have one
            if (animator != null)
            {
                animator.SetTrigger("Hurt");
            }
        }
    }

    void Die()
    {
        isDead = true;

        // Play death animation if you have one
        if (animator != null)
        {
            animator.SetBool("isDead", true);
        }

        // Disable player movement
        GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        
        // Disable player controls (if you have a movement script)
        var moveScript = GetComponent<MonoBehaviour>();
        if (moveScript != null)
        {
            moveScript.enabled = false;
        }

        // Show game over after a delay
        Invoke("GameOver", 2f);
    }

    void GameOver()
    {
        Debug.Log("Game Over!");
        
        // Notify GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "Health: " + currentHealth.ToString();
        }
    }

    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        UpdateHealthUI();
    }
}
