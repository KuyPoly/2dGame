using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class collectItems : MonoBehaviour
{
    public static int itemsCollected = 0;
    public TextMeshProUGUI itemsText;

    void Start()
    {
        itemsCollected = 0;
        UpdateItemsText();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the object has the "Item" tag
        if (other.gameObject.CompareTag("Item"))
        {
            // Add point
            itemsCollected++;
            
            // Update UI text
            UpdateItemsText();
            
            // Destroy the item
            Destroy(other.gameObject);
        }
    }

    void UpdateItemsText()
    {
        if (itemsText != null)
        {
            itemsText.text = "Items: " + itemsCollected.ToString();
        }
    }
}
