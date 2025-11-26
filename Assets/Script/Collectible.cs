using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Collectible : MonoBehaviour
{
    [Header("Collectible Settings")]
    public int value = 1;
    public ParticleSystem pickupEffect;
    public AudioClip pickupSound;

    bool collected = false;

    void Start()
    {
        var col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;

        collected = true;

        // Play particle effect if assigned
        if (pickupEffect != null)
        {
            var ps = Instantiate(pickupEffect, transform.position, Quaternion.identity);
            ps.Play();
            Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
        }

        // Play sound
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        }

        // Notify game manager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ItemCollected(value);
        }
        else
        {
            Debug.LogWarning("Collectible collected but no GameManager found in scene. Add a GameManager object with the GameManager script.");
        }

        Destroy(gameObject);
    }
}
