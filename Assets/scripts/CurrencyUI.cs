using UnityEngine;
using TMPro; // Required for TextMeshPro

public class CurrencyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI goldText;

    private void Start()
    {
        if (CurrencyManager.Instance != null)
        {
            // 1. Set initial gold value when the game starts
            UpdateGoldText(CurrencyManager.Instance.CurrentGold);

            // 2. Subscribe to future gold changes
            CurrencyManager.Instance.OnGoldChanged += UpdateGoldText;
        }
    }

    private void OnDestroy()
    {
        // Always unsubscribe when destroyed to prevent memory leaks
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnGoldChanged -= UpdateGoldText;
        }
    }

    private void UpdateGoldText(int newAmount)
    {
        goldText.text = $"Gold: {newAmount}";
    }
}
