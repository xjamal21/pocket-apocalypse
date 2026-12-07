using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ResolutionDropdownUI : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private WindowModeDropdownUI windowModeDropdownUI;

    private readonly List<Resolution> filteredResolutions = new List<Resolution>();

    private void Awake()
    {
        if (resolutionDropdown == null)
            resolutionDropdown = GetComponent<TMP_Dropdown>();
    }

    private void OnEnable()
    {
        PopulateResolutions();

        if (resolutionDropdown != null)
            resolutionDropdown.onValueChanged.AddListener(ApplyResolution);
    }

    private void OnDisable()
    {
        if (resolutionDropdown != null)
            resolutionDropdown.onValueChanged.RemoveListener(ApplyResolution);
    }

    public void PopulateResolutions()
    {
        if (resolutionDropdown == null)
            return;

        filteredResolutions.Clear();
        resolutionDropdown.ClearOptions();

        Resolution[] allResolutions = Screen.resolutions;
        HashSet<string> seenSizes = new HashSet<string>();
        List<string> optionLabels = new List<string>();

        int currentResolutionIndex = 0;

        for (int i = 0; i < allResolutions.Length; i++)
        {
            Resolution res = allResolutions[i];
            string sizeKey = $"{res.width}x{res.height}";

            if (!seenSizes.Add(sizeKey))
                continue;

            filteredResolutions.Add(res);
            optionLabels.Add($"{res.width} x {res.height}");

            if (res.width == Screen.currentResolution.width &&
                res.height == Screen.currentResolution.height)
            {
                currentResolutionIndex = filteredResolutions.Count - 1;
            }
        }

        resolutionDropdown.AddOptions(optionLabels);
        resolutionDropdown.SetValueWithoutNotify(currentResolutionIndex);
        resolutionDropdown.RefreshShownValue();
    }

    public bool TryGetSelectedResolution(out Resolution selectedResolution)
    {
        int index = resolutionDropdown != null ? resolutionDropdown.value : -1;
        if (index >= 0 && index < filteredResolutions.Count)
        {
            selectedResolution = filteredResolutions[index];
            return true;
        }

        selectedResolution = default;
        return false;
    }

    public void ApplySelectedResolution()
    {
        if (!TryGetSelectedResolution(out Resolution selected))
            return;

        FullScreenMode mode = windowModeDropdownUI != null
            ? windowModeDropdownUI.GetSelectedFullScreenMode()
            : Screen.fullScreenMode;

        Screen.SetResolution(selected.width, selected.height, mode);
    }

    public void ApplyResolution(int _)
    {
        ApplySelectedResolution();
    }
}