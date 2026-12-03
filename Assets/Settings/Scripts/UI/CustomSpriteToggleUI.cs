using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CustomSpriteToggleUI : MonoBehaviour
{
    [SerializeField] private Toggle toggle;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image knobImage;
    [SerializeField] private TMP_Text stateText;

    [Header("On State")]
    [SerializeField] private Sprite blueBackgroundSprite;
    [SerializeField] private Sprite blueKnobSprite;
    [SerializeField] private float knobOnX = 24f;

    [Header("Off State")]
    [SerializeField] private Sprite grayBackgroundSprite;
    [SerializeField] private Sprite grayKnobSprite;
    [SerializeField] private float knobOffX = -24f;

    private void Awake()
    {
        if (toggle == null)
            toggle = GetComponent<Toggle>();
    }

    private void OnEnable()
    {
        if (toggle != null)
        {
            toggle.onValueChanged.AddListener(ApplyVisualState);
            ApplyVisualState(toggle.isOn);
        }
    }

    private void OnDisable()
    {
        if (toggle != null)
            toggle.onValueChanged.RemoveListener(ApplyVisualState);
    }

    public void ApplyVisualState(bool isOn)
    {
        if (backgroundImage != null)
            backgroundImage.sprite = isOn ? blueBackgroundSprite : grayBackgroundSprite;

        if (knobImage != null)
        {
            knobImage.sprite = isOn ? blueKnobSprite : grayKnobSprite;
            RectTransform knobRect = knobImage.rectTransform;
            knobRect.anchoredPosition = new Vector2(isOn ? knobOnX : knobOffX, knobRect.anchoredPosition.y);
        }

        if (stateText != null)
            stateText.text = isOn ? "On" : "Off";
    }
}