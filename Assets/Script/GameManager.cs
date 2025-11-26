using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Collectible Counts")]
    public int totalItems = 0;
    public int collectedItems = 0;

    [Header("UI Panels")]
    public GameObject startMenuPanel;
    public GameObject gameUIPanel;
    public GameObject winPanel;
    public GameObject gameOverPanel;

    [Header("UI Text")]
    public TextMeshProUGUI itemsText;
    public TextMeshProUGUI winText;
    public TextMeshProUGUI gameOverText;

    [Header("Win Settings")]
    public bool gameWon = false;
    public bool gameStarted = false;
    public string winMessage = "You Win!";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        // Force all panels off first
        if (startMenuPanel != null) startMenuPanel.SetActive(false);
        if (gameUIPanel != null) gameUIPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        
        // Then show start menu
        ShowStartMenu();
    }

    void ShowStartMenu()
    {
        gameStarted = false;
        Time.timeScale = 1f; // Don't pause - buttons need normal time to work
        
        if (startMenuPanel != null) startMenuPanel.SetActive(true);
        if (gameUIPanel != null) gameUIPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        
        // Disable player controls manually
        DisablePlayer();
        
        Debug.Log("Start Menu Shown");
    }

    public void StartGame()
    {
        gameStarted = true;
        Time.timeScale = 1f; // Resume game
        
        if (startMenuPanel != null) startMenuPanel.SetActive(false);
        if (gameUIPanel != null) gameUIPanel.SetActive(true);
        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        
        Debug.Log("Game Started!");
        
        // Enable player controls
        EnablePlayer();
        
        // Count total items in scene
        UpdateTotalItems();
        collectedItems = 0;
        UpdateItemsUI();
    }

    void UpdateTotalItems()
    {
        // Count items with "Item" tag
        GameObject[] items = GameObject.FindGameObjectsWithTag("Item");
        totalItems = items.Length;
        
        Debug.Log($"Total items in scene: {totalItems}");
    }

    public void ItemCollected(int amount = 1)
    {
        if (!gameStarted || gameWon) return;
        
        collectedItems += amount;
        UpdateItemsUI();
        
        Debug.Log($"Collected: {collectedItems}/{totalItems}");
        
        // Don't auto-win - player needs to reach altar
        if (collectedItems >= totalItems && totalItems > 0)
        {
            Debug.Log("All items collected! Find the altar to complete the game!");
        }
    }

    void UpdateItemsUI()
    {
        if (itemsText != null)
        {
            itemsText.text = "Items: " + collectedItems + "/" + totalItems;
        }
    }

    public void WinGame()
    {
        gameWon = true;
        Time.timeScale = 0f; // Pause game
        
        Debug.Log(winMessage);
        
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
        
        if (winText != null)
        {
            winText.text = winMessage;
        }
        
        // Disable player controls
        DisablePlayer();
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        
        if (gameOverText != null)
        {
            gameOverText.text = "Game Over!";
        }
        
        DisablePlayer();
    }

    void DisablePlayer()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            var rb = player.GetComponent<Rigidbody2D>();
            if (rb != null) rb.velocity = Vector2.zero;
            
            // Disable movement and attack scripts
            var scripts = player.GetComponents<MonoBehaviour>();
            foreach (var script in scripts)
            {
                if (script != null && script.GetType().Name != "PlayerHealth")
                {
                    script.enabled = false;
                }
            }
        }
    }

    void EnablePlayer()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            // Enable all scripts
            var scripts = player.GetComponents<MonoBehaviour>();
            foreach (var script in scripts)
            {
                if (script != null)
                {
                    script.enabled = true;
                }
            }
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}
