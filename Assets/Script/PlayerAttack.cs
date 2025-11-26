using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public int attackDamage = 20;
    public float attackRange = 1.5f;
    public float attackCooldown = 0.5f;
    public LayerMask enemyLayer;

    [Header("Attack Point")]
    public Transform attackPoint;
    public Vector2 attackOffset = new Vector2(0.8f, 0f);

    [Header("Effects")]
    public ParticleSystem attackEffect;
    public GameObject attackVisual; // Simple sprite effect
    
    [Header("Key Binding")]
    public KeyCode attackKey = KeyCode.Space;

    private float lastAttackTime = 0f;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    public static event System.Action<Vector2, float> OnPlayerAttack;

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Create attack point if not assigned
        if (attackPoint == null)
        {
            GameObject point = new GameObject("AttackPoint");
            point.transform.parent = transform;
            point.transform.localPosition = attackOffset;
            attackPoint = point.transform;
        }

        // Setup particle system
        if (attackEffect != null)
        {
            attackEffect.transform.SetParent(transform);
            attackEffect.transform.localPosition = new Vector3(attackOffset.x, attackOffset.y, 0);
            
            // Configure particle system for 2D
            var main = attackEffect.main;
            main.startLifetime = 0.5f;
            main.startSpeed = 5f;
            main.startSize = 0.5f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            
            // Make sure renderer is visible
            var renderer = attackEffect.GetComponent<ParticleSystemRenderer>();
            if (renderer != null)
            {
                // Fix the material issue - use default sprite shader
                renderer.material = new Material(Shader.Find("Sprites/Default"));
                renderer.sortingLayerName = "attack";
                renderer.sortingOrder = 1000;
            }
        }
    }

    void Update()
    {
        // Update attack point position based on player direction
        if (spriteRenderer != null && attackPoint != null)
        {
            if (spriteRenderer.flipX)
            {
                attackPoint.localPosition = new Vector3(-attackOffset.x, attackOffset.y, 0);
                if (attackEffect != null)
                    attackEffect.transform.localPosition = new Vector3(-attackOffset.x, attackOffset.y, 0);
            }
            else
            {
                attackPoint.localPosition = new Vector3(attackOffset.x, attackOffset.y, 0);
                if (attackEffect != null)
                    attackEffect.transform.localPosition = new Vector3(attackOffset.x, attackOffset.y, 0);
            }
        }

        // Check for attack input
        if (Input.GetKeyDown(attackKey) && Time.time >= lastAttackTime + attackCooldown)
        {
            Attack();
            lastAttackTime = Time.time;
        }
    }

    void Attack()
    {
        Debug.Log("ATTACK TRIGGERED!");

        // Play attack animation
        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        // Play particle effect
        if (attackEffect != null)
        {
            attackEffect.Clear();
            attackEffect.Play();
        }

        // Show visual effect (sprite-based) - optional, can remove if using particles
        if (attackVisual != null)
        {
            GameObject effect = Instantiate(attackVisual, attackPoint.position, Quaternion.identity);
            effect.transform.position = new Vector3(effect.transform.position.x, effect.transform.position.y, 0);
            Destroy(effect, 0.5f);
        }

        // Detect enemies in range
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        Debug.Log("Enemies hit: " + hitEnemies.Length);

        // Damage all enemies hit
        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
                Debug.Log("Damaged enemy!");
            }
        }
    }

    // Visualize attack range in editor
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
