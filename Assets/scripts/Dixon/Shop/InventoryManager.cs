using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public const int MaxSlots = 8;

    public List<ShopItemData> OwnedItems { get; } = new List<ShopItemData>();

    public event Action OnInventoryChanged;

    public bool HasFreeSlot()
    {
        return OwnedItems.Count < MaxSlots;
    }

    public bool AddItem(ShopItemData item)
    {
        if (item == null || !HasFreeSlot())
            return false;

        OwnedItems.Add(item);
        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool RemoveItem(ShopItemData item)
    {
        if (item == null || !OwnedItems.Remove(item))
            return false;

        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool HasIngredients(List<ShopItemData> ingredients)
    {
        if (ingredients == null || ingredients.Count == 0)
            return true;

        List<ShopItemData> tempCopy = new List<ShopItemData>(OwnedItems);
        foreach (ShopItemData req in ingredients)
        {
            if (req == null || !tempCopy.Remove(req))
                return false;
        }
        return true;
    }

    public bool CraftItem(ShopItemData resultItem, List<ShopItemData> ingredients)
    {
        if (resultItem == null || !HasIngredients(ingredients))
            return false;

        int netSlotChange = -ingredients.Count + 1;
        if (OwnedItems.Count + netSlotChange > MaxSlots)
            return false;

        foreach (ShopItemData req in ingredients)
        {
            OwnedItems.Remove(req);
        }

        OwnedItems.Add(resultItem);
        OnInventoryChanged?.Invoke();
        return true;
    }

    public void SwapSlots(int indexA, int indexB)
    {
        if (indexA == indexB) return;
        if (indexA < 0 || indexA >= OwnedItems.Count) return;
        if (indexB < 0 || indexB >= OwnedItems.Count) return;

        ShopItemData temp = OwnedItems[indexA];
        OwnedItems[indexA] = OwnedItems[indexB];
        OwnedItems[indexB] = temp;

        OnInventoryChanged?.Invoke();
    }
}