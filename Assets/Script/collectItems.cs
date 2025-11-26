using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class collectItems : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the object has the "Item" tag
        if (other.gameObject.CompareTag("Item"))
        {
            // Notify GameManager
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ItemCollected();
            }
            
            // Destroy the item
            Destroy(other.gameObject);
        }
    }
}
