using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FpsLimitStepperUI : MonoBehaviour
{
    [SerializeField] private Button decreaseButton;
    [SerializeField] private Button increaseButton;
    [SerializeField] private TMP_Text fpsValueText;
    [SerializeField] private int[] fpsOptions = { 30, 60, 120, 144, 240, -1 };

    private int currentIndex = 1;

    public int CurrentFps => (fpsOptions != null && fpsOptions.Length > 0)
        ? fpsOptions[Mathf.Clamp(currentIndex, 0, fpsOptions.Length - 1)]
        : 60;

    private void OnEnable()
    {
        if (decreaseButton != null)
            decreaseButton.onClick.AddListener(PreviousOption);

        if (increaseButton != null)
            increaseButton.onClick.AddListener(NextOption);

        RefreshDisplay();
    }

    private void OnDisable()
    {
        if (decreaseButton != null)
            decreaseButton.onClick.RemoveListener(PreviousOption);

        if (increaseButton != null)
            increaseButton.onClick.RemoveListener(NextOption);
    }

    public void SetFps(int targetFps)
    {
        if (fpsOptions == null || fpsOptions.Length == 0)
            return;

        int matchedIndex = Array.IndexOf(fpsOptions, targetFps);
        currentIndex = matchedIndex >= 0 ? matchedIndex : 1;
        RefreshDisplay();
    }

    private void PreviousOption()
    {
        if (fpsOptions == null || fpsOptions.Length == 0)
            return;

        currentIndex = (currentIndex - 1 + fpsOptions.Length) % fpsOptions.Length;
        RefreshDisplay();
    }

    private void NextOption()
    {
        if (fpsOptions == null || fpsOptions.Length == 0)
            return;

        currentIndex = (currentIndex + 1) % fpsOptions.Length;
        RefreshDisplay();
    }

    private void RefreshDisplay()
    {
        if (fpsValueText == null)
            return;

        int targetFps = CurrentFps;
        fpsValueText.text = targetFps < 0 ? "Unlimited" : targetFps.ToString();
    }
}