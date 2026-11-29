using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemCardUI : MonoBehaviour
{
    [Header("Card UI References")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private Button cardButton;

    private ShopItemData itemData;
    private Action<ShopItemData> onCardClicked;

    public void Setup(ShopItemData data, bool isOwned, Action<ShopItemData> clickCallback)
    {
        itemData = data;
        onCardClicked = clickCallback;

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

    private void HandleClick()
    {
        onCardClicked?.Invoke(itemData);
    }
}