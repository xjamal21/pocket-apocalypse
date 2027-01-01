using UnityEngine;

public enum UpgradeType
{
    Leveled,
    OneTime,
    Consumable
}

[CreateAssetMenu(menuName = "BiteDash/Upgrade")]
public class BiteDashUpgrade : ScriptableObject
{
    public string upgradeId;       
    public string upgradeName;
    public string shortEffectText;
    public Sprite icon;
    public UpgradeType upgradeType = UpgradeType.Leveled;
    public int[] levelPrices;
}