using System;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private int startingGold = 1500;

    public int CurrentGold { get; private set; }

    public event Action<int> OnGoldChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        CurrentGold = startingGold;
    }

    public void AddGold(int amount)
    {
        if (amount <= 0) return;
        CurrentGold += amount;
        OnGoldChanged?.Invoke(CurrentGold);
    }

    public bool HasEnoughGold(int amount)
    {
        return CurrentGold >= amount;
    }

    public bool TrySpendGold(int amount)
    {
        if (amount <= 0) return true;
        if (CurrentGold < amount) return false;

        CurrentGold -= amount;
        OnGoldChanged?.Invoke(CurrentGold);
        return true;
    }

    public void DeductGoldAllowDebt(int amount)
    {
        if (amount <= 0) return;
        CurrentGold -= amount;
        OnGoldChanged?.Invoke(CurrentGold);
    }
}