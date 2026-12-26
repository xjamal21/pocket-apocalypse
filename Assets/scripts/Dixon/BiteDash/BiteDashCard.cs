using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BiteDashCard : MonoBehaviour
{
    public Image iconImage;
    public TMP_Text nameText;
    public TMP_Text effectText;
    public TMP_Text priceText;

    public void Setup(BiteDashUpgrade upgrade)
    {
        if (iconImage != null) iconImage.sprite = upgrade.icon;
        if (nameText != null) nameText.text = upgrade.upgradeName;
        if (effectText != null) effectText.text = upgrade.shortEffectText;

        if (priceText != null)
        {
            if (upgrade.levelPrices != null && upgrade.levelPrices.Length > 0)
                priceText.text = $"${upgrade.levelPrices[0]}";
            else
                priceText.text = "FREE";
        }
    }
}