using UnityEngine;
using TMPro;

public class CurrencyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI goldText;

    private void Start()
    {
        if (CurrencyManager.Instance != null)
        {
            UpdateGoldText(CurrencyManager.Instance.CurrentGold);
            CurrencyManager.Instance.OnGoldChanged += UpdateGoldText;
        }
        else
        {
            Debug.LogError("CurrencyManager.Instance is NULL! Make sure CurrencyManager is in the scene and sets Instance in Awake().");
        }
    }

    private void OnDestroy()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnGoldChanged -= UpdateGoldText;
        }
    }

    private void UpdateGoldText(int newAmount)
    {
        if (goldText != null)
        {
            goldText.text = $"Gold: {newAmount}";
        }
    }
}
