using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [Header("Shop Data")]
    [SerializeField] private List<ShopItemData> allItems = new List<ShopItemData>();
    [SerializeField] private int startingGold = 1500;

    [Header("Grid & Prefab")]
    [SerializeField] private ShopItemCardUI itemCardPrefab;
    [SerializeField] private Transform contentParent;

    [Header("Category Tab Buttons")]
    [SerializeField] private Button attackTabButton;
    [SerializeField] private Button magicTabButton;
    [SerializeField] private Button healthTabButton;
    [SerializeField] private Button miscTabButton;

    [Header("Details Panel UI")]
    [SerializeField] private Image previewIcon;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemDescText;
    [SerializeField] private TextMeshProUGUI detailsPriceText;
    [SerializeField] private Button buyButton;
    [SerializeField] private TextMeshProUGUI buyButtonText;

    [Header("Optional Currency Display")]
    [SerializeField] private TextMeshProUGUI currencyText;

    private int currentGold;
    private ItemCategory currentCategory = ItemCategory.Attack;
    private ShopItemData selectedItem;
    private readonly HashSet<ShopItemData> ownedUniqueItems = new HashSet<ShopItemData>();

    private void Start()
    {
        currentGold = startingGold;
        UpdateCurrencyUI();

        if (attackTabButton != null) attackTabButton.onClick.AddListener(() => SelectCategory(ItemCategory.Attack));
        if (magicTabButton != null) magicTabButton.onClick.AddListener(() => SelectCategory(ItemCategory.Magic));
        if (healthTabButton != null) healthTabButton.onClick.AddListener(() => SelectCategory(ItemCategory.Health));
        if (miscTabButton != null) miscTabButton.onClick.AddListener(() => SelectCategory(ItemCategory.Misc));

        if (buyButton != null) buyButton.onClick.AddListener(TryBuySelectedItem);

      
        ClearDetailsPanel();
        SelectCategory(ItemCategory.Attack);
    }

    public void SelectCategory(ItemCategory category)
    {
        currentCategory = category;
        PopulateGrid();
    }

    private void PopulateGrid()
    {
        
        for (int i = contentParent.childCount - 1; i >= 0; i--)
        {
            Destroy(contentParent.GetChild(i).gameObject);
        }

        ShopItemData firstItemInCategory = null;

        foreach (ShopItemData item in allItems)
        {
            if (item == null || item.category != currentCategory) continue;

            if (firstItemInCategory == null) firstItemInCategory = item;

            ShopItemCardUI card = Instantiate(itemCardPrefab, contentParent);
            bool isOwned = item.isUnique && ownedUniqueItems.Contains(item);
            card.Setup(item, isOwned, SelectItem);
        }

     
        if (firstItemInCategory != null)
        {
            SelectItem(firstItemInCategory);
        }
        else
        {
            ClearDetailsPanel();
        }
    }

    public void SelectItem(ShopItemData item)
    {
        selectedItem = item;

        if (previewIcon != null)
        {
            previewIcon.sprite = item.icon;
            previewIcon.enabled = item.icon != null;
        }

        if (itemNameText != null)
        {
            itemNameText.text = item.itemName;
        }

        if (itemDescText != null)
        {
            if (string.IsNullOrWhiteSpace(item.specialEffectDescription))
            {
                itemDescText.text = item.statsDescription;
            }
            else
            {
                itemDescText.text = $"{item.statsDescription}\n\n{item.specialEffectDescription}";
            }
        }

        RefreshBuyButtonState();
    }

    private void RefreshBuyButtonState()
    {
        if (selectedItem == null) return;

        bool isOwned = selectedItem.isUnique && ownedUniqueItems.Contains(selectedItem);
        bool canAfford = currentGold >= selectedItem.price;

        if (detailsPriceText != null)
        {
            detailsPriceText.text = isOwned ? "OWNED" : $"${selectedItem.price}";
        }

        if (buyButton != null)
        {
            buyButton.interactable = !isOwned && canAfford;
        }

        if (buyButtonText != null)
        {
            if (isOwned) buyButtonText.text = "OWNED";
            else if (!canAfford) buyButtonText.text = "NOT ENOUGH";
            else buyButtonText.text = "BUY";
        }
    }

    private void TryBuySelectedItem()
    {
        if (selectedItem == null) return;
        if (selectedItem.isUnique && ownedUniqueItems.Contains(selectedItem)) return;
        if (currentGold < selectedItem.price) return;

        currentGold -= selectedItem.price;
        UpdateCurrencyUI();

        if (selectedItem.isUnique)
        {
            ownedUniqueItems.Add(selectedItem);
            PopulateGrid();
        }

        RefreshBuyButtonState();
        Debug.Log($"Purchased: {selectedItem.itemName} (Remaining Gold: {currentGold})");
    }

    private void ClearDetailsPanel()
    {
        selectedItem = null;
        if (previewIcon != null) previewIcon.enabled = false;
        if (itemNameText != null) itemNameText.text = "SELECT AN ITEM";
        if (itemDescText != null) itemDescText.text = "";
        if (detailsPriceText != null) detailsPriceText.text = "";
        if (buyButton != null) buyButton.interactable = false;
        if (buyButtonText != null) buyButtonText.text = "BUY";
    }

    private void UpdateCurrencyUI()
    {
        if (currencyText != null)
        {
            currencyText.text = $"${currentGold}";
        }
    }
}