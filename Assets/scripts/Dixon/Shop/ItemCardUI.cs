using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ShopItemCardUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Card UI References")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private Button cardButton;

    [Header("Juice & Colors")]
    [SerializeField] private Color normalBorderColor = new Color(0.25f, 0.38f, 0.55f, 1f);
    [SerializeField] private Color selectedBorderColor = new Color(1f, 0.85f, 0.25f, 1f);
    [SerializeField] private float hoverScale = 1.06f;
    [SerializeField] private float animSpeed = 16f;

    private ShopItemData itemData;
    private Action<ShopItemData> onCardClicked;
    private bool isHovered;
    private bool isSelected;
    private Vector3 targetScale = Vector3.one;
    private Coroutine popCoroutine;

    public ShopItemData ItemData => itemData;

    private void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * animSpeed);
    }

    public void Setup(ShopItemData data, bool isOwned, Action<ShopItemData> clickCallback)
    {
        itemData = data;
        onCardClicked = clickCallback;
        isHovered = false;
        isSelected = false;
        targetScale = Vector3.one;

        if (backgroundImage != null)
        {
            backgroundImage.color = normalBorderColor;
        }

        if (iconImage != null)
        {
            iconImage.sprite = data.icon;
            iconImage.enabled = data.icon != null;
            iconImage.color = isOwned ? new Color(1f, 1f, 1f, 0.45f) : Color.white;
        }

        if (priceText != null)
        {
            priceText.text = isOwned ? "OWNED" : $"${data.price}";
        }

        if (cardButton != null)
        {
            cardButton.onClick.RemoveAllListeners();
            cardButton.onClick.AddListener(HandleClick);
        }
    }

    public void PlaySpawnPop(float delay)
    {
        if (popCoroutine != null) StopCoroutine(popCoroutine);
        popCoroutine = StartCoroutine(SpawnPopRoutine(delay));
    }

    private IEnumerator SpawnPopRoutine(float delay)
    {
        transform.localScale = Vector3.zero;
        if (delay > 0f) yield return new WaitForSecondsRealtime(delay);

        float elapsed = 0f;
        float duration = 0.14f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float scale = Mathf.Sin(t * Mathf.PI * 0.65f) / Mathf.Sin(Mathf.PI * 0.65f);
            transform.localScale = Vector3.one * scale;
            yield return null;
        }

        transform.localScale = targetScale;
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        if (backgroundImage != null)
        {
            backgroundImage.color = isSelected ? selectedBorderColor : normalBorderColor;
        }
        UpdateTargetScale();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        UpdateTargetScale();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        UpdateTargetScale();
    }

    private void UpdateTargetScale()
    {
        if (isHovered || isSelected)
            targetScale = Vector3.one * hoverScale;
        else
            targetScale = Vector3.one;
    }

    private void HandleClick()
    {
        transform.localScale = Vector3.one * 0.92f;
        onCardClicked?.Invoke(itemData);
    }
}