using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FpsLimitStepperUI : MonoBehaviour
{
    [SerializeField] private Button decreaseButton;
    [SerializeField] private Button increaseButton;
    [SerializeField] private TMP_Text fpsValueText;
    [SerializeField] private int[] fpsOptions = { 30, 60, 120, 144, 240, -1 };

    private int currentIndex = 1; // Defaults to 60 FPS

    private void OnEnable()
    {
        decreaseButton.onClick.AddListener(PreviousOption);
        increaseButton.onClick.AddListener(NextOption);
        RefreshDisplay();
    }

    private void OnDisable()
    {
        decreaseButton.onClick.RemoveListener(PreviousOption);
        increaseButton.onClick.RemoveListener(NextOption);
    }

    private void PreviousOption()
    {
        currentIndex = (currentIndex - 1 + fpsOptions.Length) % fpsOptions.Length;
        RefreshDisplay();
    }

    private void NextOption()
    {
        currentIndex = (currentIndex + 1) % fpsOptions.Length;
        RefreshDisplay();
    }

    private void RefreshDisplay()
    {
        int targetFps = fpsOptions[currentIndex];
        fpsValueText.text = targetFps < 0 ? "Unlimited" : targetFps.ToString();
        Application.targetFrameRate = targetFps;
    }
}