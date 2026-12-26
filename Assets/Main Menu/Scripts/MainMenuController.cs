using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Names (Must Be in Build Settings)")]
    [SerializeField] private string gameplaySceneName = "Gameplay";
    [SerializeField] private string trainingArenaSceneName = ""; // Leave blank to use placeholder log/hook until ready
    [SerializeField] private string settingsSceneName = "Game Settings";
    [SerializeField] private string creditsSceneName = "Credits";

    [Header("Optional Links")]
    [SerializeField] private string feedbackUrl = "";

    [Header("Optional In-Scene Settings Modal (If Not Using a Separate Scene)")]
    [SerializeField] private GameObject settingsModal;

    public void OnPlayClicked()
    {
        if (string.IsNullOrWhiteSpace(gameplaySceneName))
        {
            Debug.LogWarning("MainMenuController: Gameplay scene name is not set.", this);
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OnTrainingArenaClicked()
    {
        if (!string.IsNullOrWhiteSpace(trainingArenaSceneName))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(trainingArenaSceneName);
            return;
        }

        // Placeholder until integrated with teammate's Training Arena scene/system
        Debug.Log("MainMenuController: Training Arena placeholder triggered.", this);
    }

    public void OnSettingsClicked()
    {
        if (settingsModal != null)
        {
            settingsModal.SetActive(true);
            return;
        }

        if (!string.IsNullOrWhiteSpace(settingsSceneName))
        {
            SceneManager.LoadScene(settingsSceneName);
        }
        else
        {
            Debug.LogWarning("MainMenuController: Assign either a settingsModal or settingsSceneName.", this);
        }
    }

    public void OnCreditsClicked()
    {
        if (string.IsNullOrWhiteSpace(creditsSceneName))
        {
            Debug.LogWarning("MainMenuController: Credits scene name is not set.", this);
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(creditsSceneName);
    }

    public void OnFeedbackClicked()
    {
        if (string.IsNullOrWhiteSpace(feedbackUrl))
        {
            Debug.LogWarning("MainMenuController: Feedback URL is not set.", this);
            return;
        }

        Application.OpenURL(feedbackUrl);
    }

    public void OnExitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}