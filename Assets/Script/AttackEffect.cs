using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AttackEffect : MonoBehaviour
{
    public float lifetime = 0.5f;
    private float timer = 0f;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spriteRenderer != null)
        {
            Debug.Log("=== ATTACK EFFECT DEBUG ===");
            Debug.Log("Position: " + transform.position);
            Debug.Log("Local Position: " + transform.localPosition);
            Debug.Log("Scale: " + transform.localScale);
            Debug.Log("Sprite: " + spriteRenderer.sprite);
            Debug.Log("Color: " + spriteRenderer.color);
            Debug.Log("Enabled: " + spriteRenderer.enabled);
            Debug.Log("Sorting Layer: " + spriteRenderer.sortingLayerName);
            Debug.Log("Sorting Order: " + spriteRenderer.sortingOrder);
            Debug.Log("Material: " + spriteRenderer.material);
            
            // Force all settings
            spriteRenderer.enabled = true;
            spriteRenderer.sortingLayerName = "attack";
            spriteRenderer.sortingOrder = 1000;
            spriteRenderer.color = Color.red;
            
            // CRITICAL: Reset material to default
            spriteRenderer.material = new Material(Shader.Find("Sprites/Default"));
            
            transform.localScale = Vector3.one * 1f; // Change this number (1f = normal size, 0.5f = half size)
            
            // Make absolutely sure it's at Z=0
            Vector3 pos = transform.position;
            pos.z = 0;
            transform.position = pos;
            
            Debug.Log("After force settings:");
            Debug.Log("New Position: " + transform.position);
            Debug.Log("New Scale: " + transform.localScale);
            Debug.Log("New Sorting Order: " + spriteRenderer.sortingOrder);
        }
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        timer += Time.deltaTime;
        
        if (spriteRenderer != null)
        {
            // Fade out
            Color color = spriteRenderer.color;
            color.a = 1 - (timer / lifetime);
            spriteRenderer.color = color;
            
            // Grow
            float scale = Mathf.Lerp(1f, 2f, timer / lifetime); // Grows from 1 to 2
            transform.localScale = Vector3.one * scale;
        }
    }
}
