using UnityEngine;

public class SettingsBackController : MonoBehaviour
{
    [SerializeField] private GameObject settingsModal;
    [SerializeField] private SettingsJsonManager settingsJsonManager;

    private void Awake()
    {
        if (settingsJsonManager == null)
            settingsJsonManager = GetComponentInParent<SettingsJsonManager>();
    }

    public void OnBackClicked()
    {
        if (settingsModal != null)
            settingsModal.SetActive(false);
    }
}