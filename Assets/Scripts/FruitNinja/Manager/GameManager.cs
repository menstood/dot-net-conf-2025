using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoSingleton<GameManager>
{
    public Text timeText;
    public Text scoreText;
    public Spawner spawner;
    
    [Header("Game Settings")]
    public float gameTime = 60f; // Game duration in seconds
    
    public int Score = 0;
    private float currentTime;
    private bool isGameActive = false; // Start as false, wait for StartGame() call
    
    private void Start()
    {
        currentTime = gameTime;
        
        // Initially hide UI elements
        if (scoreText != null)
            scoreText.gameObject.SetActive(false);
        if (timeText != null)
            timeText.gameObject.SetActive(false);
            
        // Stop spawner initially
        if (spawner != null)
            spawner.StopSpawning();
            
        UpdateUI();
        StartGame();
    }
    
    public void StartGame()
    {
        currentTime = gameTime;
        Score = 0;
        isGameActive = true;
        
        // Activate UI elements
        if (scoreText != null)
            scoreText.gameObject.SetActive(true);
        if (timeText != null)
            timeText.gameObject.SetActive(true);
            
        // Start spawning
        if (spawner != null)
            spawner.StartSpawning();
            
        UpdateUI();
        Debug.Log("Game Started!");
    }
    
    private void Update()
    {
        if (isGameActive)
        {
            currentTime -= Time.deltaTime;
            
            if (currentTime <= 0)
            {
                currentTime = 0;
                GameOver();
            }
            
            UpdateUI();
        }
    }

    public void AddScore(int points)
    {
        if (isGameActive)
        {
            Score += points;
            UpdateUI();
        }
    }
    
    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + Score.ToString();
        }
        
        if (timeText != null)
        {
            int minutes = Mathf.FloorToInt(currentTime / 60);
            int seconds = Mathf.FloorToInt(currentTime % 60);
            timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }
    
    public void GameOver()
    {
        isGameActive = false;
        
        // Stop spawning
        if (spawner != null)
            spawner.StopSpawning();
            
        Debug.Log($"Game Over! Final Score: {Score}");
        // Add game over logic here (pause game, show game over screen, etc.)
    }
    
    public bool IsGameActive()
    {
        return isGameActive;
    }
    
    public void RestartGame()
    {
        currentTime = gameTime;
        Score = 0;
        isGameActive = true;
        UpdateUI();
    }
}
