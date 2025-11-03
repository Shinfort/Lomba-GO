using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Game Manager untuk handle game state, objectives, dan UI
/// Singleton pattern
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI objectiveText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private Slider healthBar;
    [SerializeField] private TextMeshProUGUI healthText;
    
    [Header("Game State")]
    [SerializeField] private string currentObjective = "Berlayar ke Pelabuhan Batavia";
    private int currentScore = 0;
    
    private ShipController playerShip;
    
    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerShip = player.GetComponent<ShipController>();
        }
        
        UpdateObjectiveUI();
        UpdateScoreUI();
    }
    
    void Update()
    {
        UpdateHealthBar();
    }
    
    public void AddScore(int points)
    {
        currentScore += points;
        UpdateScoreUI();
        Debug.Log($"Score increased by {points}. Total: {currentScore}");
    }
    
    public void SetObjective(string newObjective)
    {
        currentObjective = newObjective;
        UpdateObjectiveUI();
        Debug.Log($"New objective: {newObjective}");
    }
    
    void UpdateObjectiveUI()
    {
        if (objectiveText != null)
        {
            objectiveText.text = "Objective: " + currentObjective;
        }
    }
    
    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore;
        }
    }
    
    void UpdateHealthBar()
    {
        if (healthBar != null && playerShip != null)
        {
            float healthPercent = playerShip.GetCurrentHealth() / playerShip.GetMaxHealth();
            healthBar.value = healthPercent;
            
            if (healthText != null)
            {
                healthText.text = $"{(int)playerShip.GetCurrentHealth()} / {(int)playerShip.GetMaxHealth()}";
            }
        }
    }
    
    public void CompleteObjective()
    {
        Debug.Log("=== OBJECTIVE COMPLETED! ===");
        AddScore(100);
        // TODO: Show completion UI, load next level
    }
    
    public int GetCurrentScore()
    {
        return currentScore;
    }
}