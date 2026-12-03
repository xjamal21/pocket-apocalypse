using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventorySlotInteract : MonoBehaviour, IPointerClickHandler
{
    [Header("References")]
    [SerializeField] private int slotIndex;
    [SerializeField] private InventoryManager inventoryManager;
    [SerializeField] private ShopManager shopManager;
    [SerializeField] private Transform iconTransform;
    [SerializeField] private Image glowFrame;

    [Header("Colors")]
    [SerializeField] private Color normalFrameColor = new Color(1f, 1f, 1f, 0f);
    [SerializeField] private Color selectedGlowColor = new Color(1f, 0.85f, 0.25f, 1f);
    [SerializeField] private Color swapFlashColor = new Color(1f, 1f, 1f, 0.9f);

    private static InventorySlotInteract currentlySelectedSlot;
    private static readonly InventorySlotInteract[] allSlots = new InventorySlotInteract[8];

    private Coroutine activeAnimRoutine;

    private bool HasItem =>
        inventoryManager != null &&
        slotIndex >= 0 &&
        slotIndex < inventoryManager.OwnedItems.Count;

    private void OnEnable()
    {
        if (slotIndex >= 0 && slotIndex < allSlots.Length)
            allSlots[slotIndex] = this;

        SetSelectedVisual(false);
    }

    private void OnDisable()
    {
        if (currentlySelectedSlot == this)
            currentlySelectedSlot = null;
    }

    public void OnPointerClick(PointerEventData eventData)
    {

        if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (!HasItem || inventoryManager == null) return;
            if (currentlySelectedSlot == this)
                ClearSelection();

            ShopItemData itemToSell = inventoryManager.OwnedItems[slotIndex];

            if (shopManager != null)
                shopManager.SellItem(itemToSell);
            else if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.AddGold(Mathf.Max(1, Mathf.RoundToInt(itemToSell.price * 0.5f)));

            inventoryManager.RemoveItem(itemToSell);
            return;
        }

        if (eventData.button != PointerEventData.InputButton.Left) return;

        if (currentlySelectedSlot == null)
        {
            if (!HasItem) return;

            currentlySelectedSlot = this;
            SetSelectedVisual(true);

            if (shopManager != null)
                shopManager.SelectItem(inventoryManager.OwnedItems[slotIndex]);

            return;
        }

        if (currentlySelectedSlot == this)
        {
            ClearSelection();
            return;
        }

        InventorySlotInteract sourceSlot = currentlySelectedSlot;
        ClearSelection();

        if (HasItem && sourceSlot.HasItem && inventoryManager != null)
        {
            inventoryManager.SwapSlots(sourceSlot.slotIndex, slotIndex);
            sourceSlot.PlaySwapLandingAnim();
            PlaySwapLandingAnim();
        }
    }

    private void ClearSelection()
    {
        if (currentlySelectedSlot != null)
        {
            currentlySelectedSlot.SetSelectedVisual(false);
            currentlySelectedSlot = null;
        }
    }

    private void SetSelectedVisual(bool selected)
    {
        if (activeAnimRoutine != null)
        {
            StopCoroutine(activeAnimRoutine);
            activeAnimRoutine = null;
        }

        if (iconTransform != null)
        {
            iconTransform.localRotation = Quaternion.identity;
            iconTransform.localScale = Vector3.one;
        }

        if (glowFrame != null)
        {
            glowFrame.color = selected ? selectedGlowColor : normalFrameColor;
        }

        if (selected && iconTransform != null)
        {
            activeAnimRoutine = StartCoroutine(SelectedWobbleRoutine());
        }
    }

    public void PlaySwapLandingAnim()
    {
        if (activeAnimRoutine != null)
            StopCoroutine(activeAnimRoutine);

        activeAnimRoutine = StartCoroutine(SwapLandingRoutine());
    }

    private IEnumerator SelectedWobbleRoutine()
    {
        float t = 0f;
        while (true)
        {
            t += Time.unscaledDeltaTime * 8f;
            float angle = Mathf.Sin(t) * 6f;
            iconTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
            iconTransform.localScale = Vector3.one * (1.08f + Mathf.Sin(t * 2f) * 0.03f);
            yield return null;
        }
    }

    private IEnumerator SwapLandingRoutine()
    {
        float duration = 0.18f;
        float elapsed = 0f;

        if (glowFrame != null)
            glowFrame.color = swapFlashColor;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float normalized = elapsed / duration;

            float scale = normalized < 0.5f
                ? Mathf.Lerp(1f, 1.24f, normalized * 2f)
                : Mathf.Lerp(1.24f, 1f, (normalized - 0.5f) * 2f);

            if (iconTransform != null)
                iconTransform.localScale = Vector3.one * scale;

            if (glowFrame != null)
                glowFrame.color = Color.Lerp(swapFlashColor, normalFrameColor, normalized);

            yield return null;
        }

        if (iconTransform != null)
        {
            iconTransform.localScale = Vector3.one;
            iconTransform.localRotation = Quaternion.identity;
        }

        if (glowFrame != null)
            glowFrame.color = normalFrameColor;

        activeAnimRoutine = null;
    }
}