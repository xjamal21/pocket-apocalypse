using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [Header("Shop Data")]
    [SerializeField] private List<ShopItemData> allItems = new List<ShopItemData>();

    [Header("Grid & Prefab")]
    [SerializeField] private ShopItemCardUI itemCardPrefab;
    [SerializeField] private Transform contentParent;

    [Header("Category Tab Buttons")]
    [SerializeField] private Button attackTabButton;
    [SerializeField] private Button magicTabButton;
    [SerializeField] private Button healthTabButton;
    [SerializeField] private Button miscTabButton;

    [Header("Tab Colors")]
    [SerializeField] private Color activeTabColor = new Color(1f, 0.85f, 0.25f, 1f);
    [SerializeField] private Color inactiveTabColor = Color.white;

    [Header("Details Panel UI")]
    [SerializeField] private Image previewIcon;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemDescText;
    [SerializeField] private TextMeshProUGUI detailsPriceText;
    [SerializeField] private Button buyButton;
    [SerializeField] private TextMeshProUGUI buyButtonText;

    [Header("Currency Display")]
    [SerializeField] private TextMeshProUGUI currencyText;

    [Header("Inventory Integration")]
    [SerializeField] private InventoryManager inventoryManager;

  

    private ItemCategory currentCategory = ItemCategory.Attack;
    private ShopItemData selectedItem;
    private readonly HashSet<ShopItemData> ownedUniqueItems = new HashSet<ShopItemData>();
    private readonly List<ShopItemCardUI> spawnedCards = new List<ShopItemCardUI>();
    private Coroutine previewBounceRoutine;

    private void OnEnable()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnGoldChanged += HandleGoldChanged;
            HandleGoldChanged(CurrencyManager.Instance.CurrentGold);
        }

        if (inventoryManager != null)
        {
            inventoryManager.OnInventoryChanged += RefreshBuyButtonState;
        }
    }

    private void OnDisable()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnGoldChanged -= HandleGoldChanged;
        }

        if (inventoryManager != null)
        {
            inventoryManager.OnInventoryChanged -= RefreshBuyButtonState;
        }
    }

    private void Start()
    {
        if (CurrencyManager.Instance != null)
        {
            HandleGoldChanged(CurrencyManager.Instance.CurrentGold);
        }

        if (attackTabButton != null) attackTabButton.onClick.AddListener(() => SelectCategory(ItemCategory.Attack));
        if (magicTabButton != null) magicTabButton.onClick.AddListener(() => SelectCategory(ItemCategory.Magic));
        if (healthTabButton != null) healthTabButton.onClick.AddListener(() => SelectCategory(ItemCategory.Health));
        if (miscTabButton != null) miscTabButton.onClick.AddListener(() => SelectCategory(ItemCategory.Misc));

        if (buyButton != null) buyButton.onClick.AddListener(TryBuySelectedItem);

        ClearDetailsPanel();
        SelectCategory(ItemCategory.Attack);
    }

    private void HandleGoldChanged(int newGold)
    {
        if (currencyText != null)
        {
            currencyText.text = $"${newGold}";
        }
        RefreshBuyButtonState();
    }

    public void SelectCategory(ItemCategory category)
    {
        currentCategory = category;
        UpdateTabVisuals();
        PopulateGrid();
    }

    private void UpdateTabVisuals()
    {
        SetButtonTint(attackTabButton, currentCategory == ItemCategory.Attack);
        SetButtonTint(magicTabButton, currentCategory == ItemCategory.Magic);
        SetButtonTint(healthTabButton, currentCategory == ItemCategory.Health);
        SetButtonTint(miscTabButton, currentCategory == ItemCategory.Misc);
    }

    private void SetButtonTint(Button btn, bool isActive)
    {
        if (btn == null) return;
        Image img = btn.GetComponent<Image>();
        if (img != null) img.color = isActive ? activeTabColor : inactiveTabColor;
    }

    private void PopulateGrid()
    {
        spawnedCards.Clear();
        for (int i = contentParent.childCount - 1; i >= 0; i--)
        {
            Destroy(contentParent.GetChild(i).gameObject);
        }

        ShopItemData firstItemInCategory = null;
        int index = 0;

        foreach (ShopItemData item in allItems)
        {
            if (item == null || item.category != currentCategory) continue;

            if (firstItemInCategory == null) firstItemInCategory = item;

            ShopItemCardUI card = Instantiate(itemCardPrefab, contentParent);
            bool isOwned = item.isUnique && ownedUniqueItems.Contains(item);
            card.Setup(item, isOwned, SelectItem);
            card.PlaySpawnPop(index * 0.025f);
            spawnedCards.Add(card);
            index++;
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

        foreach (ShopItemCardUI card in spawnedCards)
        {
            card.SetSelected(card.ItemData == item);
        }

        if (previewIcon != null)
        {
            previewIcon.sprite = item.icon;
            previewIcon.enabled = item.icon != null;
            if (previewIcon.enabled)
            {
                if (previewBounceRoutine != null) StopCoroutine(previewBounceRoutine);
                previewBounceRoutine = StartCoroutine(PunchScaleRoutine(previewIcon.transform, 1.18f, 0.16f));
            }
        }

        if (itemNameText != null) itemNameText.text = item.itemName;

        if (itemDescText != null)
        {
            itemDescText.text = string.IsNullOrWhiteSpace(item.specialEffectDescription)
                ? item.statsDescription
                : $"{item.statsDescription}\n\n{item.specialEffectDescription}";
        }

        RefreshBuyButtonState();
    }

    private void RefreshBuyButtonState()
    {
        if (selectedItem == null) return;

        bool isOwned = selectedItem.isUnique && ownedUniqueItems.Contains(selectedItem);
        bool canAfford = CurrencyManager.Instance != null && CurrencyManager.Instance.HasEnoughGold(selectedItem.price);
        bool hasSpace = inventoryManager == null || inventoryManager.HasFreeSlot();

        if (detailsPriceText != null)
            detailsPriceText.text = isOwned ? "OWNED" : $"${selectedItem.price}";

        if (buyButton != null)
            buyButton.interactable = !isOwned && canAfford && hasSpace;

        if (buyButtonText != null)
        {
            if (isOwned) buyButtonText.text = "OWNED";
            else if (!hasSpace) buyButtonText.text = "FULL";
            else if (!canAfford) buyButtonText.text = "NOT ENOUGH";
            else buyButtonText.text = "BUY";
        }
    }

    private void TryBuySelectedItem()
    {
        if (selectedItem == null || CurrencyManager.Instance == null) return;
        if (selectedItem.isUnique && ownedUniqueItems.Contains(selectedItem)) return;
        if (inventoryManager != null && !inventoryManager.HasFreeSlot()) return;
        if (!CurrencyManager.Instance.TrySpendGold(selectedItem.price)) return;

        if (inventoryManager != null)
        {
            inventoryManager.AddItem(selectedItem);
        }

        if (buyButton != null)
            StartCoroutine(PunchScaleRoutine(buyButton.transform, 1.12f, 0.14f));

        if (selectedItem.isUnique)
        {
            ownedUniqueItems.Add(selectedItem);
            PopulateGrid();
        }

        RefreshBuyButtonState();
    }

    private IEnumerator PunchScaleRoutine(Transform target, float punchScale, float duration)
    {
        float half = duration * 0.5f;
        float elapsed = 0f;

        while (elapsed < half)
        {
            elapsed += Time.unscaledDeltaTime;
            target.localScale = Vector3.Lerp(Vector3.one, Vector3.one * punchScale, elapsed / half);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < half)
        {
            elapsed += Time.unscaledDeltaTime;
            target.localScale = Vector3.Lerp(Vector3.one * punchScale, Vector3.one, elapsed / half);
            yield return null;
        }

        target.localScale = Vector3.one;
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


    [Header("Selling")]
    [Range(0.1f, 0.95f)]
    [SerializeField] private float sellRefundMultiplier = 0.5f;

    public int GetSellValue(ShopItemData item)
    {
        if (item == null) return 0;
        return Mathf.Max(1, Mathf.RoundToInt(item.price * sellRefundMultiplier));
    }

    public void SellItem(ShopItemData item)
    {
        if (item == null || CurrencyManager.Instance == null) return;

        int refundAmount = GetSellValue(item);
        CurrencyManager.Instance.AddGold(refundAmount);

        if (item.isUnique && ownedUniqueItems.Contains(item))
        {
            ownedUniqueItems.Remove(item);
            PopulateGrid();
        }
        else
        {
            RefreshBuyButtonState();
        }
    }
}