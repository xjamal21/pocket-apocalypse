using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SliderValueLabelUI : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text valueText;
    [SerializeField] private string suffix = ""; // e.g., "" for "0"-"100", or "%" for "0%"-"100%"

    private void Awake()
    {
        if (slider == null)
            slider = GetComponent<Slider>();
    }

    private void OnEnable()
    {
        if (slider != null)
        {
            slider.onValueChanged.AddListener(UpdateLabel);
            UpdateLabel(slider.value);
        }
    }

    private void OnDisable()
    {
        if (slider != null)
            slider.onValueChanged.RemoveListener(UpdateLabel);
    }

    public void UpdateLabel(float value)
    {
        if (valueText != null)
            valueText.text = $"{Mathf.RoundToInt(value)}{suffix}";
    }
}