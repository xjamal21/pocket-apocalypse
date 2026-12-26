using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsBackController : MonoBehaviour
{
    [Header("Main Menu Scene (Must Be in Build Settings)")]
    [SerializeField] private string mainMenuSceneName = "Main Menu";

    public void OnBackClicked()
    {
        if (string.IsNullOrWhiteSpace(mainMenuSceneName))
        {
            Debug.LogWarning("SettingsBackController: Main Menu scene name is not set.", this);
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}