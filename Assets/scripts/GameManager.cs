using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject deathPanel;
    public GameObject pausePanel;
    public static bool isPaused = false;

    public void TriggerDeathScreen()
    {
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
}
