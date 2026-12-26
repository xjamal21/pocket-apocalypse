using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Added for TextMeshPro UI

public class GameManager : MonoBehaviour
{
    // Added Singleton so other scripts (like enemies) can easily report stats
    public static GameManager Instance { get; private set; }

    [Header("UI Panels")]
    public GameObject deathPanel;
    public GameObject pausePanel;
    public static bool isPaused = false;

    [Header("Death Screen Stats UI")]
    public TextMeshProUGUI killsText;
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI timeText;

    // Tracked run stats
    private int enemiesKilled = 0;
    private int goldEarned = 0;
    private float survivalTime = 0f;
    private bool isDead = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Update()
    {
        // Only count survival time while alive and not paused
        if (!isDead && !isPaused)
        {
            survivalTime += Time.deltaTime;
        }
    }

    // Call this from your enemy script when an enemy dies
    public void AddKill(int goldReward = 0)
    {
        enemiesKilled++;
        goldEarned += goldReward;
    }

    public void TriggerDeathScreen()
    {
        isDead = true;

        // Format survival time into MM:SS
        int minutes = Mathf.FloorToInt(survivalTime / 60f);
        int seconds = Mathf.FloorToInt(survivalTime % 60f);

        // Update the UI text elements before showing the panel
        if (killsText != null) killsText.text = $"Enemy Killed: {enemiesKilled}";
        if (goldText != null) goldText.text = $"Gold Earned: {goldEarned}";
        if (timeText != null) timeText.text = $"Time Survived: {minutes:00}:{seconds:00}";

        deathPanel.SetActive(true);
        Time.timeScale = 0f; // Pauses enemies, spawners, and movement
    }

    public void PauseGame()
    {
        // Prevent pausing if the death screen is already open
        if (deathPanel != null && deathPanel.activeSelf) return;

        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Must reset timeScale before reloading!
        isPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f; // Must reset timeScale before loading main menu!
        isPaused = false;
        SceneManager.LoadScene("Main Menu");
    }
}
