using TMPro;
using UnityEngine;

public class CurrencyText : MonoBehaviour
{
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private string prefix = "$";

    private void OnEnable()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnGoldChanged += UpdateText;
            UpdateText(CurrencyManager.Instance.CurrentGold);
        }
    }

    private void Start()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnGoldChanged -= UpdateText;
            CurrencyManager.Instance.OnGoldChanged += UpdateText;
            UpdateText(CurrencyManager.Instance.CurrentGold);
        }
    }

    private void OnDisable()
    {
        if (CurrencyManager.Instance != null)
            CurrencyManager.Instance.OnGoldChanged -= UpdateText;
    }

    private void UpdateText(int amount)
    {
        goldText.text = $"{prefix}{amount}";
    }
}