using UnityEngine;
using UnityEngine.UI;

public class PersistentStyledCursor : MonoBehaviour
{
    public static PersistentStyledCursor Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private RectTransform cursorRect;
    [SerializeField] private Image cursorImage;

    [Header("Cursor Sprites")]
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private Sprite pressedSprite;

    [Header("Feel")]
    [SerializeField] private bool hideSystemCursor = true;
    [SerializeField] private float pressedScale = 0.9f;
    [SerializeField] private float scaleLerpSpeed = 24f;
    [SerializeField] private Vector2 hotspotOffset = Vector2.zero;

    private Vector3 targetScale = Vector3.one;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (cursorRect == null && cursorImage != null)
            cursorRect = cursorImage.rectTransform;

        if (cursorImage != null && defaultSprite != null)
            cursorImage.sprite = defaultSprite;

        ApplyCursorVisibility();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
            ApplyCursorVisibility();
    }

    private void Update()
    {
        if (cursorRect == null)
            return;

        // Follow pointer in screen space (works with Screen Space - Overlay)
        Vector2 pointerPos = Input.mousePosition;
        cursorRect.position = pointerPos + hotspotOffset;

        bool isPressed = Input.GetMouseButton(0);

        if (cursorImage != null)
        {
            if (isPressed && pressedSprite != null)
                cursorImage.sprite = pressedSprite;
            else if (defaultSprite != null)
                cursorImage.sprite = defaultSprite;
        }

        targetScale = isPressed ? Vector3.one * pressedScale : Vector3.one;
        cursorRect.localScale = Vector3.Lerp(
            cursorRect.localScale,
            targetScale,
            Time.unscaledDeltaTime * scaleLerpSpeed
        );
    }

    public void SetCursorVisibility(bool visible)
    {
        hideSystemCursor = !visible;
        ApplyCursorVisibility();

        if (cursorImage != null)
            cursorImage.enabled = visible;
    }

    private void ApplyCursorVisibility()
    {
        Cursor.visible = !hideSystemCursor;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Cursor.visible = true;
        }
    }
}