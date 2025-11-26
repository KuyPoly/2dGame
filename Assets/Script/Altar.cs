using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Altar : MonoBehaviour
{
    [Header("Visual Feedback")]
    public GameObject inactiveSprite;
    public GameObject activeSprite;
    public ParticleSystem activationEffect;
    
    [Header("UI")]
    public GameObject interactPrompt; // "Press E to complete" text
    
    private bool isActive = false;
    private bool playerNearby = false;

    void Start()
    {
        UpdateVisuals();
        if (interactPrompt != null)
            interactPrompt.SetActive(false);
    }

    void Update()
    {
        // Check if player collected all items
        if (GameManager.Instance != null)
        {
            bool allItemsCollected = GameManager.Instance.collectedItems >= GameManager.Instance.totalItems 
                                     && GameManager.Instance.totalItems > 0;
            
            if (allItemsCollected && !isActive)
            {
                ActivateAltar();
            }
        }

        // Check for interaction
        if (isActive && playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            CompleteGame();
        }
    }

    void ActivateAltar()
    {
        isActive = true;
        UpdateVisuals();
        
        if (activationEffect != null)
        {
            activationEffect.Play();
        }
        
        Debug.Log("Altar activated! Go to the altar to win!");
    }

    void UpdateVisuals()
    {
        if (inactiveSprite != null)
            inactiveSprite.SetActive(!isActive);
        
        if (activeSprite != null)
            activeSprite.SetActive(isActive);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            
            if (isActive && interactPrompt != null)
            {
                interactPrompt.SetActive(true);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            
            if (interactPrompt != null)
            {
                interactPrompt.SetActive(false);
            }
        }
    }

    void CompleteGame()
    {
        Debug.Log("Game completed at altar!");
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.WinGame();
        }
    }
}
