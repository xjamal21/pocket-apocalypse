using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private InventoryManager inventoryManager;
    [SerializeField] private List<Image> slotIcons = new List<Image>();

    private void OnEnable()
    {
        if (inventoryManager != null)
        {
            inventoryManager.OnInventoryChanged += RefreshUI;
            RefreshUI();
        }
    }

    private void OnDisable()
    {
        if (inventoryManager != null)
            inventoryManager.OnInventoryChanged -= RefreshUI;
    }

    public void RefreshUI()
    {
        if (inventoryManager == null) return;

        for (int i = 0; i < slotIcons.Count; i++)
        {
            if (slotIcons[i] == null) continue;

            if (i < inventoryManager.OwnedItems.Count && inventoryManager.OwnedItems[i] != null)
            {
                slotIcons[i].sprite = inventoryManager.OwnedItems[i].icon;
                slotIcons[i].enabled = true;
            }
            else
            {
                slotIcons[i].sprite = null;
                slotIcons[i].enabled = false;
            }
        }
    }
}