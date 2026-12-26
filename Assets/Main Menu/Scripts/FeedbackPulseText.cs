using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class FeedbackPulseText : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    [SerializeField] private RectTransform targetRect;
    [SerializeField] private TMP_Text label;

    [Header("Pulse Animation")]
    [SerializeField] private float minScale = 0.97f;
    [SerializeField] private float maxScale = 1.07f;
    [SerializeField] private float pulseSpeed = 3.2f;

    [Header("Colors")]
    [SerializeField] private Color normalColor = new Color(1f, 0.82f, 0.35f, 1f);
    [SerializeField] private Color hoverColor = new Color(0.31f, 0.89f, 0.92f, 1f);

    private float phase;
    private bool isHovered;

    private void Awake()
    {
        if (targetRect == null)
            targetRect = transform as RectTransform;

        if (label == null)
            label = GetComponentInChildren<TMP_Text>();

        if (label != null)
            label.text = "Wanna file a complain?";
    }

    private void OnEnable()
    {
        phase = 0f;
        ApplyColor();
    }

    private void Update()
    {
        if (targetRect == null)
            return;

        phase += Time.unscaledDeltaTime * pulseSpeed;
        float t = (Mathf.Sin(phase) + 1f) * 0.5f; // 0..1 smooth wave
        float scale = Mathf.Lerp(minScale, maxScale, t);
        targetRect.localScale = Vector3.one * scale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        ApplyColor();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        ApplyColor();
    }

    private void ApplyColor()
    {
        if (label != null)
            label.color = isHovered ? hoverColor : normalColor;
    }
}