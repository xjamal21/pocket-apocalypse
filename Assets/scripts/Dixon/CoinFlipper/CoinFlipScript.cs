using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CoinFlipApp : MonoBehaviour
{
    public enum CoinSide { Heads, Tails }

    [Header("Coin Sprites")]
    [SerializeField] private Sprite headsSprite;
    [SerializeField] private Sprite tailsSprite;
    [SerializeField] private Sprite[] spinFrames;

    [Header("UI Text")]
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text betText;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text outcomeText;

    [Header("UI Images & Buttons")]
    [SerializeField] private Image coinImage;
    [SerializeField] private Button flipButton;
    [SerializeField] private Button headsButton;
    [SerializeField] private Button tailsButton;
    [SerializeField] private Button[] betButtons;

    [Header("Button Highlight Colors")]
    [SerializeField] private Color selectedColor = new Color(1f, 0.85f, 0.25f);
    [SerializeField] private Color unselectedColor = Color.white;

    [Header("Spin Settings")]
    [SerializeField] private float spinDuration = 6f;
    [SerializeField] private float startFrameDelay = 0.02f;
    [SerializeField] private float endFrameDelay = 0.25f;
    [SerializeField] private int spinLoops = 4;

    private CoinSide? chosenSide = null;
    private int currentBet = 0;
    private Button selectedBetButton = null;
    private bool isFlipping = false;

    private void Awake()
    {
        if (headsButton != null) headsButton.onClick.AddListener(SelectHeads);
        if (tailsButton != null) tailsButton.onClick.AddListener(SelectTails);
        if (flipButton != null) flipButton.onClick.AddListener(OnFlipPressed);

        // Order expected in Bet Buttons array: [0]=10, [1]=50, [2]=100, [3]=Half, [4]=All
        if (betButtons != null && betButtons.Length >= 5)
        {
            if (betButtons[0] != null) betButtons[0].onClick.AddListener(() => { SetFlatBet(10); HighlightBetButton(betButtons[0]); });
            if (betButtons[1] != null) betButtons[1].onClick.AddListener(() => { SetFlatBet(50); HighlightBetButton(betButtons[1]); });
            if (betButtons[2] != null) betButtons[2].onClick.AddListener(() => { SetFlatBet(100); HighlightBetButton(betButtons[2]); });
            if (betButtons[3] != null) betButtons[3].onClick.AddListener(() => { SetHalfBet(); HighlightBetButton(betButtons[3]); });
            if (betButtons[4] != null) betButtons[4].onClick.AddListener(() => { SetAllInBet(); HighlightBetButton(betButtons[4]); });
        }
    }

    private void OnEnable()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnGoldChanged += HandleGoldChanged;
        }

        chosenSide = null;
        currentBet = 0;
        selectedBetButton = null;

        UpdateSideVisuals();
        UpdateBetButtonVisuals();
        RefreshUI();

        if (resultText != null) resultText.text = "CHOOSE SIDE";
        if (outcomeText != null) outcomeText.text = "PICK A BET";
    }

    private void OnDisable()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnGoldChanged -= HandleGoldChanged;
        }
    }

    private void HandleGoldChanged(int newGold)
    {
        ClampBetToGold();
        RefreshUI();
    }

    public void SelectHeads()
    {
        if (isFlipping) return;
        chosenSide = CoinSide.Heads;
        UpdateSideVisuals();
        RefreshUI();
        if (resultText != null) resultText.text = "SIDE: HEADS";
    }

    public void SelectTails()
    {
        if (isFlipping) return;
        chosenSide = CoinSide.Tails;
        UpdateSideVisuals();
        RefreshUI();
        if (resultText != null) resultText.text = "SIDE: TAILS";
    }

    public void SetFlatBet(int amount)
    {
        if (isFlipping) return;
        int gold = Mathf.Max(0, GetGold());
        currentBet = Mathf.Clamp(amount, 0, gold);
        RefreshUI();
    }

    public void SetHalfBet()
    {
        if (isFlipping) return;
        int gold = Mathf.Max(0, GetGold());
        currentBet = gold > 0 ? Mathf.Max(1, gold / 2) : 0;
        RefreshUI();
    }

    public void SetAllInBet()
    {
        if (isFlipping) return;
        currentBet = Mathf.Max(0, GetGold());
        RefreshUI();
    }

    public void HighlightBetButton(Button clickedButton)
    {
        if (isFlipping) return;
        selectedBetButton = clickedButton;
        UpdateBetButtonVisuals();
    }

    public void OnFlipPressed()
    {
        if (isFlipping || !chosenSide.HasValue) return;
        if (CurrencyManager.Instance == null) return;
        if (currentBet <= 0 || !CurrencyManager.Instance.HasEnoughGold(currentBet)) return;

        StartCoroutine(FlipSequence(currentBet, chosenSide.Value));
    }

    private IEnumerator FlipSequence(int wager, CoinSide pickedSide)
    {
        isFlipping = true;
        SetButtonsInteractable(false);

        if (resultText != null)
        {
            resultText.text = "SPINNING...";
        }

        if (outcomeText != null)
        {
            outcomeText.text = "GOOD LUCK...";
            outcomeText.color = Color.white;
        }

        if (spinFrames != null && spinFrames.Length > 0 && coinImage != null)
        {
            int totalSteps = Mathf.Max(1, spinLoops * spinFrames.Length);
            float[] rawWeights = new float[totalSteps];
            float weightSum = 0f;

            for (int step = 0; step < totalSteps; step++)
            {
                float progress = totalSteps > 1 ? (float)step / (totalSteps - 1) : 1f;
                float eased = Mathf.Pow(progress, 2f);
                float weight = Mathf.Lerp(startFrameDelay, endFrameDelay, eased);
                rawWeights[step] = weight;
                weightSum += weight;
            }

            float scale = spinDuration / Mathf.Max(0.01f, weightSum);

            for (int step = 0; step < totalSteps; step++)
            {
                int frameIndex = step % spinFrames.Length;
                coinImage.sprite = spinFrames[frameIndex];
                yield return new WaitForSeconds(rawWeights[step] * scale);
            }
        }
        else
        {
            yield return new WaitForSeconds(spinDuration);
        }

        CoinSide landedSide = Random.value >= 0.5f ? CoinSide.Heads : CoinSide.Tails;
        bool won = landedSide == pickedSide;

        if (coinImage != null)
        {
            coinImage.sprite = landedSide == CoinSide.Heads ? headsSprite : tailsSprite;
        }

        if (resultText != null)
        {
            resultText.text = $"LANDED: {landedSide.ToString().ToUpper()}";
        }

        if (won)
        {
            CurrencyManager.Instance.AddGold(wager);
            if (outcomeText != null)
            {
                outcomeText.text = $"WIN! +{wager} G";
                outcomeText.color = new Color(0.25f, 1f, 0.45f);
            }
        }
        else
        {
            int totalLoss = wager * 2;
            CurrencyManager.Instance.DeductGoldAllowDebt(totalLoss);

            if (outcomeText != null)
            {
                outcomeText.text = $"LOSS! -{totalLoss} G";
                outcomeText.color = new Color(1f, 0.35f, 0.35f);
            }
        }

        ClampBetToGold();
        isFlipping = false;
        SetButtonsInteractable(true);
        RefreshUI();
    }

    private void ClampBetToGold()
    {
        int gold = Mathf.Max(0, GetGold());
        if (currentBet > gold)
        {
            currentBet = gold;
        }
    }

    private void UpdateSideVisuals()
    {
        if (headsButton != null && headsButton.image != null)
            headsButton.image.color = (chosenSide == CoinSide.Heads) ? selectedColor : unselectedColor;

        if (tailsButton != null && tailsButton.image != null)
            tailsButton.image.color = (chosenSide == CoinSide.Tails) ? selectedColor : unselectedColor;
    }

    private void UpdateBetButtonVisuals()
    {
        if (betButtons == null) return;
        foreach (Button btn in betButtons)
        {
            if (btn != null && btn.image != null)
            {
                btn.image.color = (btn == selectedBetButton) ? selectedColor : unselectedColor;
            }
        }
    }

    private void RefreshUI()
    {
        int gold = GetGold();
        if (goldText != null) goldText.text = $"{gold} G";
        if (betText != null) betText.text = $"BET: {currentBet} G (LOSS: -{currentBet * 2} G)";
        if (flipButton != null)
        {
            flipButton.interactable = !isFlipping && chosenSide.HasValue && currentBet > 0 && currentBet <= gold;
        }
    }

    private void SetButtonsInteractable(bool active)
    {
        if (flipButton != null) flipButton.interactable = active;
        if (headsButton != null) headsButton.interactable = active;
        if (tailsButton != null) tailsButton.interactable = active;

        if (betButtons != null)
        {
            foreach (Button btn in betButtons)
            {
                if (btn != null) btn.interactable = active;
            }
        }
    }

    private int GetGold()
    {
        return CurrencyManager.Instance != null ? CurrencyManager.Instance.CurrentGold : 0;
    }
}