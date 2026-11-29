using UnityEngine;

public enum ItemCategory
{
    Attack,
    Magic,
    Health,
    Misc
}

[CreateAssetMenu(fileName = "NewShopItem", menuName = "Shop/Shop Item Data")]
public class ShopItemData : ScriptableObject
{
    [Header("Basic Info")]
    public string itemName = "New Item";
    public ItemCategory category = ItemCategory.Attack;
    public Sprite icon;
    public int price = 100;

    [Header("Purchase Rules")]
    [Tooltip("Check this for upgraded items with special passives/actives that can only be bought once.")]
    public bool isUnique = false;

    [Header("Stats & Effects")]
    [TextArea(2, 4)]
    public string statsDescription = "+10 Attack Damage";

    [TextArea(2, 5)]
    public string specialEffectDescription = "";
}