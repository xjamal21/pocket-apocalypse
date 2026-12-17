using System.Collections;
using UnityEngine;

public class DestructibleProp : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 2;
    [SerializeField] private int damagePerHit = 1;
    [SerializeField] private float hitFlashDuration = 0.08f;

    [Header("Coin Drops")]
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private int minCoins = 1;
    [SerializeField] private int maxCoins = 3;
    [SerializeField] private float scatterRadius = 0.6f;

    [Header("Optional VFX")]
    [SerializeField] private GameObject breakVfxPrefab;

    private int currentHealth;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Coroutine flashRoutine;
    private bool isBroken;

    private void Awake()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TakeDamage(damagePerHit);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TakeDamage(damagePerHit);
    }

    public void TakeDamage(int damage = 1)
    {
        if (isBroken) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Break();
        }
        else if (spriteRenderer != null)
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(HitFlash());
        }
    }

    private IEnumerator HitFlash()
    {
        spriteRenderer.color = new Color(1f, 0.45f, 0.45f, 1f);
        yield return new WaitForSeconds(hitFlashDuration);
        spriteRenderer.color = originalColor;
    }

    private void Break()
    {
        isBroken = true;

        if (breakVfxPrefab != null)
        {
            Instantiate(breakVfxPrefab, transform.position, Quaternion.identity);
        }

        DropCoins();
        Destroy(gameObject);
    }

    private void DropCoins()
    {
        if (coinPrefab == null || maxCoins <= 0) return;

        int dropCount = Random.Range(minCoins, maxCoins + 1);
        for (int i = 0; i < dropCount; i++)
        {
            GameObject coinObj = Instantiate(coinPrefab, transform.position, Quaternion.identity);

            Vector2 randomOffset = Random.insideUnitCircle.normalized * Random.Range(0.25f, scatterRadius);
            Vector3 targetPos = transform.position + (Vector3)randomOffset;

            if (coinObj.TryGetComponent(out CoinPickup pickup))
            {
                pickup.PopTo(targetPos);
            }
            else
            {
                coinObj.transform.position = targetPos;
            }
        }
    }
}