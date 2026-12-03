using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsJsonManager : MonoBehaviour
{
    [Header("Active Tab Panels")]
    [SerializeField] private GameObject videoPanel;
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject controlsPanel;

    [Header("Video UI")]
    [SerializeField] private TMP_Dropdown windowModeDropdown;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private Toggle vignetteToggle;
    [SerializeField] private Toggle vsyncToggle;

    [Header("Audio UI (0 - 100)")]
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider mainVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private Slider hostileVolumeSlider;

    [Header("Controls UI (10 Keybind Buttons)")]
    [SerializeField] private KeybindButtonUI moveUpKeybind;
    [SerializeField] private KeybindButtonUI moveLeftKeybind;
    [SerializeField] private KeybindButtonUI moveRightKeybind;
    [SerializeField] private KeybindButtonUI moveDownKeybind;
    [SerializeField] private KeybindButtonUI abilityTriggerKeybind;
    [SerializeField] private KeybindButtonUI activeItemsKeybind;
    [SerializeField] private KeybindButtonUI itemShopKeybind;
    [SerializeField] private KeybindButtonUI phoneMenuKeybind;
    [SerializeField] private KeybindButtonUI toggleFpsIndicatorKeybind;
    [SerializeField] private KeybindButtonUI toggleHudKeybind;

    private string SaveFilePath => Path.Combine(Application.dataPath, "Settings/settings.json");

    public GameSettingsData CurrentSettings { get; private set; } = new GameSettingsData();

    private void Awake()
    {
        LoadFromJson();
    }

    public void LoadFromJson()
    {
        if (File.Exists(SaveFilePath))
        {
            string json = File.ReadAllText(SaveFilePath);
            CurrentSettings = JsonUtility.FromJson<GameSettingsData>(json) ?? new GameSettingsData();
        }
        else
        {
            CurrentSettings = new GameSettingsData();
            SaveToJson();
        }

        ApplySettingsToSystemAndUI();
    }

    public void SaveCurrentUIToJson()
    {
        if (windowModeDropdown != null)
            CurrentSettings.windowModeIndex = windowModeDropdown.value;

        if (resolutionDropdown != null && resolutionDropdown.options.Count > 0)
        {
            string label = resolutionDropdown.options[resolutionDropdown.value].text;
            string[] parts = label.Split('x');
            if (parts.Length == 2 &&
                int.TryParse(parts[0].Trim(), out int w) &&
                int.TryParse(parts[1].Trim(), out int h))
            {
                CurrentSettings.resolutionWidth = w;
                CurrentSettings.resolutionHeight = h;
            }
        }

        if (vignetteToggle != null)
            CurrentSettings.vignetteOn = vignetteToggle.isOn;

        if (vsyncToggle != null)
            CurrentSettings.vsyncOn = vsyncToggle.isOn;

        CurrentSettings.fpsLimit = Application.targetFrameRate;

        if (musicVolumeSlider != null) CurrentSettings.musicVolume = musicVolumeSlider.value;
        if (mainVolumeSlider != null) CurrentSettings.mainVolume = mainVolumeSlider.value;
        if (sfxVolumeSlider != null) CurrentSettings.sfxVolume = sfxVolumeSlider.value;
        if (hostileVolumeSlider != null) CurrentSettings.hostileVolume = hostileVolumeSlider.value;

        if (moveUpKeybind != null) CurrentSettings.moveUp = moveUpKeybind.CurrentKey;
        if (moveLeftKeybind != null) CurrentSettings.moveLeft = moveLeftKeybind.CurrentKey;
        if (moveRightKeybind != null) CurrentSettings.moveRight = moveRightKeybind.CurrentKey;
        if (moveDownKeybind != null) CurrentSettings.moveDown = moveDownKeybind.CurrentKey;
        if (abilityTriggerKeybind != null) CurrentSettings.abilityTrigger = abilityTriggerKeybind.CurrentKey;
        if (activeItemsKeybind != null) CurrentSettings.activeItems = activeItemsKeybind.CurrentKey;
        if (itemShopKeybind != null) CurrentSettings.itemShop = itemShopKeybind.CurrentKey;
        if (phoneMenuKeybind != null) CurrentSettings.phoneMenu = phoneMenuKeybind.CurrentKey;
        if (toggleFpsIndicatorKeybind != null) CurrentSettings.toggleFpsIndicator = toggleFpsIndicatorKeybind.CurrentKey;
        if (toggleHudKeybind != null) CurrentSettings.toggleHud = toggleHudKeybind.CurrentKey;

        SaveToJson();
    }

    public void DiscardUnsavedChanges()
    {
        LoadFromJson();
    }

    public void ResetActiveTabToDefault()
    {
        if (videoPanel != null && videoPanel.activeInHierarchy)
        {
            ResetVideoTabToDefault();
        }
        else if (audioPanel != null && audioPanel.activeInHierarchy)
        {
            ResetAudioTabToDefault();
        }
        else if (controlsPanel != null && controlsPanel.activeInHierarchy)
        {
            ResetControlsTabToDefault();
        }
    }

    public void ResetVideoTabToDefault()
    {
        GameSettingsData defaults = new GameSettingsData();
        CurrentSettings.windowModeIndex = defaults.windowModeIndex;
        CurrentSettings.resolutionWidth = defaults.resolutionWidth;
        CurrentSettings.resolutionHeight = defaults.resolutionHeight;
        CurrentSettings.vignetteOn = defaults.vignetteOn;
        CurrentSettings.vsyncOn = defaults.vsyncOn;
        CurrentSettings.fpsLimit = defaults.fpsLimit;

        ApplySettingsToSystemAndUI();
        SaveToJson();
    }

    public void ResetAudioTabToDefault()
    {
        GameSettingsData defaults = new GameSettingsData();
        CurrentSettings.musicVolume = defaults.musicVolume;
        CurrentSettings.mainVolume = defaults.mainVolume;
        CurrentSettings.sfxVolume = defaults.sfxVolume;
        CurrentSettings.hostileVolume = defaults.hostileVolume;

        ApplySettingsToSystemAndUI();
        SaveToJson();
    }

    public void ResetControlsTabToDefault()
    {
        GameSettingsData defaults = new GameSettingsData();
        CurrentSettings.moveUp = defaults.moveUp;
        CurrentSettings.moveLeft = defaults.moveLeft;
        CurrentSettings.moveRight = defaults.moveRight;
        CurrentSettings.moveDown = defaults.moveDown;
        CurrentSettings.abilityTrigger = defaults.abilityTrigger;
        CurrentSettings.activeItems = defaults.activeItems;
        CurrentSettings.itemShop = defaults.itemShop;
        CurrentSettings.phoneMenu = defaults.phoneMenu;
        CurrentSettings.toggleFpsIndicator = defaults.toggleFpsIndicator;
        CurrentSettings.toggleHud = defaults.toggleHud;

        ApplySettingsToSystemAndUI();
        SaveToJson();
    }

    private void SaveToJson()
    {
        string json = JsonUtility.ToJson(CurrentSettings, true);
        File.WriteAllText(SaveFilePath, json);
    }

    private void ApplySettingsToSystemAndUI()
    {
        if (windowModeDropdown != null && windowModeDropdown.options.Count > 0)
        {
            windowModeDropdown.SetValueWithoutNotify(
                Mathf.Clamp(CurrentSettings.windowModeIndex, 0, windowModeDropdown.options.Count - 1));
            windowModeDropdown.RefreshShownValue();
        }

        if (resolutionDropdown != null && resolutionDropdown.options.Count > 0)
        {
            string targetLabel = $"{CurrentSettings.resolutionWidth} x {CurrentSettings.resolutionHeight}";
            int matchedIndex = resolutionDropdown.options.FindIndex(opt => opt.text == targetLabel);
            if (matchedIndex >= 0)
            {
                resolutionDropdown.SetValueWithoutNotify(matchedIndex);
                resolutionDropdown.RefreshShownValue();
            }
        }

        if (vignetteToggle != null)
            vignetteToggle.isOn = CurrentSettings.vignetteOn;

        if (vsyncToggle != null)
            vsyncToggle.isOn = CurrentSettings.vsyncOn;

        if (musicVolumeSlider != null) musicVolumeSlider.value = CurrentSettings.musicVolume;
        if (mainVolumeSlider != null) mainVolumeSlider.value = CurrentSettings.mainVolume;
        if (sfxVolumeSlider != null) sfxVolumeSlider.value = CurrentSettings.sfxVolume;
        if (hostileVolumeSlider != null) hostileVolumeSlider.value = CurrentSettings.hostileVolume;

        if (moveUpKeybind != null) moveUpKeybind.SetKey(CurrentSettings.moveUp, notify: false);
        if (moveLeftKeybind != null) moveLeftKeybind.SetKey(CurrentSettings.moveLeft, notify: false);
        if (moveRightKeybind != null) moveRightKeybind.SetKey(CurrentSettings.moveRight, notify: false);
        if (moveDownKeybind != null) moveDownKeybind.SetKey(CurrentSettings.moveDown, notify: false);
        if (abilityTriggerKeybind != null) abilityTriggerKeybind.SetKey(CurrentSettings.abilityTrigger, notify: false);
        if (activeItemsKeybind != null) activeItemsKeybind.SetKey(CurrentSettings.activeItems, notify: false);
        if (itemShopKeybind != null) itemShopKeybind.SetKey(CurrentSettings.itemShop, notify: false);
        if (phoneMenuKeybind != null) phoneMenuKeybind.SetKey(CurrentSettings.phoneMenu, notify: false);
        if (toggleFpsIndicatorKeybind != null) toggleFpsIndicatorKeybind.SetKey(CurrentSettings.toggleFpsIndicator, notify: false);
        if (toggleHudKeybind != null) toggleHudKeybind.SetKey(CurrentSettings.toggleHud, notify: false);

        FullScreenMode mode = CurrentSettings.windowModeIndex switch
        {
            0 => FullScreenMode.ExclusiveFullScreen,
            1 => FullScreenMode.FullScreenWindow,
            2 => FullScreenMode.Windowed,
            _ => FullScreenMode.FullScreenWindow
        };

        Screen.SetResolution(CurrentSettings.resolutionWidth, CurrentSettings.resolutionHeight, mode);
        QualitySettings.vSyncCount = CurrentSettings.vsyncOn ? 1 : 0;
        Application.targetFrameRate = CurrentSettings.fpsLimit;
    }
}