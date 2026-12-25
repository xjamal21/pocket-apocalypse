using UnityEngine;

[CreateAssetMenu(menuName = "BiteDash/Upgrade")]
public class BiteDashUpgrade : ScriptableObject
{
    public string upgradeName;
    public string shortEffectText;
    public Sprite icon;
    public int[] levelPrices;
}