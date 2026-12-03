using UnityEngine;

public class SettingsResetController : MonoBehaviour
{
    [SerializeField] private SettingsJsonManager settingsJsonManager;

    private void Awake()
    {
        if (settingsJsonManager == null)
            settingsJsonManager = GetComponent<SettingsJsonManager>();
    }

    public void ResetActiveTabToDefault()
    {
        if (settingsJsonManager == null)
        {
            Debug.LogWarning("SettingsResetController: Missing SettingsJsonManager reference.", this);
            return;
        }

        settingsJsonManager.ResetActiveTabToDefault();
    }

    public void ResetVideoDefaults()
    {
        if (settingsJsonManager != null)
            settingsJsonManager.ResetVideoTabToDefault();
    }

    public void ResetAudioDefaults()
    {
        if (settingsJsonManager != null)
            settingsJsonManager.ResetAudioTabToDefault();
    }

    public void ResetControlsDefaults()
    {
        if (settingsJsonManager != null)
            settingsJsonManager.ResetControlsTabToDefault();
    }
}