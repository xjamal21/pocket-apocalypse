using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsJsonManager : MonoBehaviour
{
    public static SettingsJsonManager Instance { get; private set; }

    [Header("Scene Visibility Guard")]
    [SerializeField] private string settingsSceneName = "Game Settings";
    [SerializeField] private GameObject dimOverlay;
    [SerializeField] private GraphicRaycaster graphicRaycaster;

    [Header("Active Tab Panels")]
    [SerializeField] private GameObject videoPanel;
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject controlsPanel;

    [Header("Video UI")]
    [SerializeField] private TMP_Dropdown windowModeDropdown;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private ResolutionDropdownUI resolutionDropdownUI;
    [SerializeField] private Toggle vignetteToggle;
    [SerializeField] private Toggle vsyncToggle;
    [SerializeField] private FpsLimitStepperUI fpsLimitStepper;

    [Header("Vignette Target")]
    [SerializeField] private Volume postProcessVolume;
    [SerializeField] private float vignetteIntensityWhenOn = 0.35f;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string mainVolumeParam = "MainVol";
    [SerializeField] private string musicVolumeParam = "MusicVol";
    [SerializeField] private string sfxVolumeParam = "SFXVol";
    [SerializeField] private string hostileVolumeParam = "HostileVol";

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

    private string SaveFilePath
    {
#if UNITY_EDITOR
        get => Path.Combine(Application.dataPath, "Settings/settings.json");
#else
        get => Path.Combine(Application.persistentDataPath, "settings.json");
#endif
    }

    public GameSettingsData CurrentSettings { get; private set; } = new GameSettingsData();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadFromJson();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool isSettingsScene = scene.name == settingsSceneName;

        if (dimOverlay != null)
            dimOverlay.SetActive(isSettingsScene);

        if (graphicRaycaster != null)
            graphicRaycaster.enabled = isSettingsScene;

        if (postProcessVolume == null)
        {
            Volume[] volumes = FindObjectsByType<Volume>();
            foreach (Volume vol in volumes)
            {
                if (vol.isGlobal)
                {
                    postProcessVolume = vol;
                    break;
                }
            }

            if (postProcessVolume == null && volumes.Length > 0)
                postProcessVolume = volumes[0];
        }

        ApplyDisplayAndFrameSettings();
        ApplyAudioVolumes(
            CurrentSettings.mainVolume,
            CurrentSettings.musicVolume,
            CurrentSettings.sfxVolume,
            CurrentSettings.hostileVolume);
        ApplyVignetteSetting(CurrentSettings.vignetteOn);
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

        if (resolutionDropdownUI != null)
            resolutionDropdownUI.PopulateResolutions();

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

        if (fpsLimitStepper != null)
            CurrentSettings.fpsLimit = fpsLimitStepper.CurrentFps;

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

        ApplyDisplayAndFrameSettings();
        ApplyAudioVolumes(
            CurrentSettings.mainVolume,
            CurrentSettings.musicVolume,
            CurrentSettings.sfxVolume,
            CurrentSettings.hostileVolume);
        ApplyVignetteSetting(CurrentSettings.vignetteOn);

        SaveToJson();
    }

    public void DiscardUnsavedChanges()
    {
        LoadFromJson();
    }

    public void PreviewAudioFromUI()
    {
        float mainVal = mainVolumeSlider != null ? mainVolumeSlider.value : CurrentSettings.mainVolume;
        float musicVal = musicVolumeSlider != null ? musicVolumeSlider.value : CurrentSettings.musicVolume;
        float sfxVal = sfxVolumeSlider != null ? sfxVolumeSlider.value : CurrentSettings.sfxVolume;
        float hostileVal = hostileVolumeSlider != null ? hostileVolumeSlider.value : CurrentSettings.hostileVolume;

        ApplyAudioVolumes(mainVal, musicVal, sfxVal, hostileVal);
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
        string directory = Path.GetDirectoryName(SaveFilePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        string json = JsonUtility.ToJson(CurrentSettings, true);
        File.WriteAllText(SaveFilePath, json);
    }

    private void ApplyAudioVolumes(float mainVol, float musicVol, float sfxVol, float hostileVol)
    {
        SetMixerVolume(mainVolumeParam, mainVol);
        SetMixerVolume(musicVolumeParam, musicVol);
        SetMixerVolume(sfxVolumeParam, sfxVol);
        SetMixerVolume(hostileVolumeParam, hostileVol);
    }

    private void SetMixerVolume(string paramName, float sliderValue0To100)
    {
        if (audioMixer == null || string.IsNullOrEmpty(paramName))
            return;

        float normalized = Mathf.Clamp01(sliderValue0To100 / 100f);
        float decibels = normalized <= 0.0001f ? -80f : Mathf.Log10(normalized) * 20f;
        audioMixer.SetFloat(paramName, decibels);
    }

    private void ApplyVignetteSetting(bool isOn)
    {
        if (postProcessVolume == null || postProcessVolume.profile == null)
            return;

        if (postProcessVolume.profile.TryGet(out Vignette vignette))
        {
            vignette.active = isOn;
            vignette.intensity.Override(isOn ? vignetteIntensityWhenOn : 0f);
        }
    }

    private void ApplyDisplayAndFrameSettings()
    {
        FullScreenMode mode = CurrentSettings.windowModeIndex switch
        {
            0 => FullScreenMode.ExclusiveFullScreen,
            1 => FullScreenMode.FullScreenWindow,
            2 => FullScreenMode.Windowed,
            _ => FullScreenMode.FullScreenWindow
        };

        int width = CurrentSettings.resolutionWidth > 0 ? CurrentSettings.resolutionWidth : Screen.width;
        int height = CurrentSettings.resolutionHeight > 0 ? CurrentSettings.resolutionHeight : Screen.height;

        if (Screen.width != width || Screen.height != height || Screen.fullScreenMode != mode)
        {
            Screen.SetResolution(width, height, mode);
        }

        QualitySettings.vSyncCount = CurrentSettings.vsyncOn ? 1 : 0;
        Application.targetFrameRate = CurrentSettings.fpsLimit;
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

        if (fpsLimitStepper != null)
            fpsLimitStepper.SetFps(CurrentSettings.fpsLimit);

        if (musicVolumeSlider != null) musicVolumeSlider.SetValueWithoutNotify(CurrentSettings.musicVolume);
        if (mainVolumeSlider != null) mainVolumeSlider.SetValueWithoutNotify(CurrentSettings.mainVolume);
        if (sfxVolumeSlider != null) sfxVolumeSlider.SetValueWithoutNotify(CurrentSettings.sfxVolume);
        if (hostileVolumeSlider != null) hostileVolumeSlider.SetValueWithoutNotify(CurrentSettings.hostileVolume);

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

        ApplyDisplayAndFrameSettings();
        ApplyAudioVolumes(
            CurrentSettings.mainVolume,
            CurrentSettings.musicVolume,
            CurrentSettings.sfxVolume,
            CurrentSettings.hostileVolume);
        ApplyVignetteSetting(CurrentSettings.vignetteOn);
    }
}