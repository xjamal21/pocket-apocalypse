using TMPro;
using UnityEngine;

public class WindowModeDropdownUI : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown windowModeDropdown;
    [SerializeField] private ResolutionDropdownUI resolutionDropdownUI;

    private void Awake()
    {
        if (windowModeDropdown == null)
            windowModeDropdown = GetComponent<TMP_Dropdown>();
    }

    private void OnEnable()
    {
        SyncDropdownToCurrentMode();

        if (windowModeDropdown != null)
            windowModeDropdown.onValueChanged.AddListener(OnWindowModeChanged);
    }

    private void OnDisable()
    {
        if (windowModeDropdown != null)
            windowModeDropdown.onValueChanged.RemoveListener(OnWindowModeChanged);
    }

    public FullScreenMode GetSelectedFullScreenMode()
    {
        int index = windowModeDropdown != null ? windowModeDropdown.value : 0;
        return index switch
        {
            0 => FullScreenMode.ExclusiveFullScreen,
            1 => FullScreenMode.FullScreenWindow,
            2 => FullScreenMode.Windowed,
            _ => FullScreenMode.FullScreenWindow
        };
    }

    private void SyncDropdownToCurrentMode()
    {
        if (windowModeDropdown == null)
            return;

        int index = Screen.fullScreenMode switch
        {
            FullScreenMode.ExclusiveFullScreen => 0,
            FullScreenMode.FullScreenWindow => 1,
            FullScreenMode.Windowed => 2,
            _ => 0
        };

        if (index < windowModeDropdown.options.Count)
        {
            windowModeDropdown.SetValueWithoutNotify(index);
            windowModeDropdown.RefreshShownValue();
        }
    }

    private void OnWindowModeChanged(int _)
    {
        if (resolutionDropdownUI != null)
        {
            resolutionDropdownUI.ApplySelectedResolution();
        }
        else
        {
            Screen.SetResolution(Screen.width, Screen.height, GetSelectedFullScreenMode());
        }
    }
}