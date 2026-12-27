using System;
using System.Collections.Generic;
using UnityEngine;

public class BiteDashSpawner : MonoBehaviour
{
    public List<BiteDashUpgrade> upgrades;
    public Transform contentParent;
    public BiteDashCard cardPrefab;

    // Fires (upgrade, newLevel). Later your CharacterStats / combat systems subscribe here.
    public event Action<BiteDashUpgrade, int> OnUpgradePurchased;

    private readonly Dictionary<BiteDashUpgrade, int> ownedLevels = new Dictionary<BiteDashUpgrade, int>();
    private readonly List<BiteDashCard> spawnedCards = new List<BiteDashCard>();

    private void Start()
    {
        Populate();
    }

    private void OnEnable()
    {
        if (CurrencyManager.Instance != null)
            CurrencyManager.Instance.OnGoldChanged += HandleGoldChanged;
    }

    private void OnDisable()
    {
        if (CurrencyManager.Instance != null)
            CurrencyManager.Instance.OnGoldChanged -= HandleGoldChanged;
    }

    public void Populate()
    {
        spawnedCards.Clear();
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);

        foreach (var upg in upgrades)
        {
            if (upg == null) continue;
            BiteDashCard card = Instantiate(cardPrefab, contentParent);
            card.Setup(upg, this);
            spawnedCards.Add(card);
        }

        RefreshAllCards();
    }

    public void ResetRun()
    {
        ownedLevels.Clear();
        RefreshAllCards();
    }

    public int GetLevel(BiteDashUpgrade upgrade)
    {
        return ownedLevels.TryGetValue(upgrade, out int level) ? level : 0;
    }

    public bool IsMaxedOrOwned(BiteDashUpgrade upgrade)
    {
        int currentLevel = GetLevel(upgrade);
        switch (upgrade.upgradeType)
        {
            case UpgradeType.OneTime:
                return currentLevel >= 1;
            case UpgradeType.Consumable:
                return false;
            case UpgradeType.Leveled:
            default:
                return upgrade.levelPrices != null &&
                       upgrade.levelPrices.Length > 0 &&
                       currentLevel >= upgrade.levelPrices.Length;
        }
    }

    public int GetCurrentPrice(BiteDashUpgrade upgrade)
    {
        if (upgrade.levelPrices == null || upgrade.levelPrices.Length == 0)
            return 0;

        if (upgrade.upgradeType == UpgradeType.Consumable || upgrade.upgradeType == UpgradeType.OneTime)
            return upgrade.levelPrices[0];

        int level = GetLevel(upgrade);
        if (level >= upgrade.levelPrices.Length)
            return 0;

        return upgrade.levelPrices[level];
    }

    public bool TryPurchase(BiteDashUpgrade upgrade)
    {
        if (upgrade == null || IsMaxedOrOwned(upgrade))
            return false;

        int price = GetCurrentPrice(upgrade);

        if (CurrencyManager.Instance != null && !CurrencyManager.Instance.TrySpendGold(price))
            return false;

        int newLevel = 1;
        if (upgrade.upgradeType != UpgradeType.Consumable)
        {
            newLevel = GetLevel(upgrade) + 1;
            ownedLevels[upgrade] = newLevel;
        }

        Debug.Log($"[BiteDash] Purchased {upgrade.upgradeName} (Lv.{newLevel}) for ${price}");
        OnUpgradePurchased?.Invoke(upgrade, newLevel);

        RefreshAllCards();
        return true;
    }

    private void HandleGoldChanged(int newGold)
    {
        RefreshAllCards();
    }

    public void RefreshAllCards()
    {
        foreach (var card in spawnedCards)
        {
            if (card != null)
                card.Refresh();
        }
    }
}