using UnityEngine;

public class HitboxTrimOverride : MonoBehaviour
{
    [Header("Settings")]
    [Range(0.3f, 0.95f)]
    [SerializeField] private float shrunkScale = 0.7f;

    public static HitboxTrimOverride Instance { get; private set; }

    private Vector3 originalScale;
    private bool isTrimmed = false;

    private void Awake()
    {
        Instance = this;
        originalScale = transform.localScale;
    }

    public void EnableTrim()
    {
        if (isTrimmed) return;
        isTrimmed = true;

        transform.localScale = originalScale * shrunkScale;
        Debug.Log($"[Upgrade] Hitbox Trim enabled -> {shrunkScale * 100f:0}% size");
    }

    public void ResetHitbox()
    {
        isTrimmed = false;
        transform.localScale = originalScale;
    }
}