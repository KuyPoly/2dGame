using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Collectible Counts")]
    public int totalItems = 0;
    public int collectedItems = 0;

    [Header("UI")]
    public TextMeshProUGUI winText;

    [Header("Win Settings")]
    public bool gameWon = false;
    [Tooltip("Time.timeScale value to set when the player wins. Set to 0 to pause.")]
    public float pauseOnWin = 0f;
    public string winMessage = "You Win!";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        UpdateTotalItems();
        if (winText != null)
            winText.gameObject.SetActive(false);
    }

    // Count all collectibles present in the scene (sums each collectible's value)
    public void UpdateTotalItems()
    {
        var collectibles = FindObjectsOfType<Collectible>();
        totalItems = 0;
        foreach (var c in collectibles)
        {
            if (c != null) totalItems += Mathf.Max(1, c.value);
        }
        collectedItems = 0;
        Debug.Log($"GameManager: total collectibles = {totalItems}");
    }

    // Call this when an item is collected
    public void ItemCollected(int amount = 1)
    {
        collectedItems += amount;
        Debug.Log($"GameManager: collected {collectedItems}/{totalItems}");
        if (!gameWon && totalItems > 0 && collectedItems >= totalItems)
        {
            WinGame();
        }
    }

    void WinGame()
    {
        gameWon = true;
        Debug.Log(winMessage);
        if (winText != null)
        {
            winText.text = winMessage;
            winText.gameObject.SetActive(true);
        }

        // Pause or change timescale
        Time.timeScale = pauseOnWin;

        // Try to disable player control scripts (keeps PlayerHealth active)
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            var rb = player.GetComponent<Rigidbody2D>();
            if (rb != null) rb.velocity = Vector2.zero;

            var behaviours = player.GetComponents<MonoBehaviour>();
            foreach (var b in behaviours)
            {
                if (b == null) continue;
                if (b.GetType() == typeof(PlayerHealth)) continue;
                b.enabled = false;
            }
        }
    }

    // Optional: reset win state and recount collectibles
    public void ResetWin()
    {
        gameWon = false;
        Time.timeScale = 1f;
        if (winText != null)
            winText.gameObject.SetActive(false);
        UpdateTotalItems();
    }
}
