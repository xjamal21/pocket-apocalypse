using UnityEngine;

public class EnemyReward : MonoBehaviour
{
    public enum EnemyVariant
    {
        Normal,
        Elite,
        Boss
    }

    [Header("Enemy Stats")]
    [SerializeField] private EnemyVariant variant = EnemyVariant.Normal;
    [SerializeField] private int level = 1;

    [Header("Gold Reward Settings")]
    [SerializeField] private int baseGold = 10;
    [SerializeField] private float goldPerLevelMultiplier = 0.25f; // +25% gold per level

    // Call this method inside enemy's Die() function
    public void GrantGoldReward()
    {
        int finalGold = CalculateGold();

        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.AddGold(finalGold);
        }

        // Added this block to record the kill and calculated gold for the death screen
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddKill(finalGold);
        }
    }


    private int CalculateGold()
    {
        // 1. Scale by level (Level 1 = 1.0x, Level 2 = 1.25x, etc.)
        float levelMultiplier = 1f + ((level - 1) * goldPerLevelMultiplier);

        // 2. Scale by variant
        float variantMultiplier = GetVariantMultiplier();

        // 3. Combine and round to a whole number
        return Mathf.RoundToInt(baseGold * levelMultiplier * variantMultiplier);
    }

    private float GetVariantMultiplier()
    {
        switch (variant)
        {
            case EnemyVariant.Elite:
                return 2.5f; // 2.5x gold
            case EnemyVariant.Boss:
                return 10f;  // 10x gold
            case EnemyVariant.Normal:
            default:
                return 1f;   // 1x gold
        }
    }
}
