using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BiteDashCard : MonoBehaviour
{
    public Image iconImage;
    public TMP_Text nameText;
    public TMP_Text effectText;
    public TMP_Text priceText;
    public Button buyButton;

    private BiteDashUpgrade upgrade;
    private BiteDashSpawner spawner;

    public void Setup(BiteDashUpgrade upgrade, BiteDashSpawner spawner)
    {
        this.upgrade = upgrade;
        this.spawner = spawner;

        if (iconImage != null) iconImage.sprite = upgrade.icon;
        if (nameText != null) nameText.text = upgrade.upgradeName;
        if (effectText != null) effectText.text = upgrade.shortEffectText;

        if (buyButton != null)
        {
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(OnBuyClicked);
        }

        Refresh();
    }

    public void Refresh()
    {
        if (upgrade == null || spawner == null) return;

        bool locked = spawner.IsMaxedOrOwned(upgrade);

        if (locked)
        {
            if (priceText != null)
                priceText.text = upgrade.upgradeType == UpgradeType.OneTime ? "OWNED" : "MAX";

            if (buyButton != null)
                buyButton.interactable = false;
            return;
        }

        int price = spawner.GetCurrentPrice(upgrade);
        if (priceText != null)
            priceText.text = price > 0 ? $"${price}" : "FREE";

        if (buyButton != null)
        {
            bool canAfford = CurrencyManager.Instance == null || CurrencyManager.Instance.HasEnoughGold(price);
            buyButton.interactable = canAfford;
        }
    }

    private void OnBuyClicked()
    {
        if (spawner != null && upgrade != null)
            spawner.TryPurchase(upgrade);
    }
}