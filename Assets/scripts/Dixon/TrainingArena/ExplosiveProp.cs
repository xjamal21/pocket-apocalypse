using System.Collections;
using UnityEngine;

public class ExplosiveProp : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float maxHealth = 2f;
    [SerializeField] private float collisionDamage = 1f;
    [SerializeField] private float explosionRadius = 3f;
    [SerializeField] private int explosionDamage = 50;
    [SerializeField] private float fuseTime = 0.2f;
    [SerializeField] private LayerMask damageableLayers = ~0;

    [Header("Visual Stages")]
    [SerializeField] private Sprite intactSprite;
    [SerializeField] private Sprite damagedSprite;
    [SerializeField] private Sprite destroyedSprite;
    [SerializeField] private float destroyedLifetime = 1.5f;
    [SerializeField] private int destroyedSortingOrder = -1;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float explosionLifetime = 1f;

    [Header("Hit Effects (Matches TrainingDummy)")]
    [SerializeField] private Material flashMaterial;
    [SerializeField] private float flashDuration = 0.06f;
    [SerializeField] private string hurtAnimState = "";

    [Header("Fuse Flash")]
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private int flashCount = 3;

    [Header("Physics & Force")]
    [SerializeField] private float knockbackForce = 12f;

    private float currentHealth;
    private bool isExploded = false;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Collider2D propCollider;
    private Material originalMaterial;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        propCollider = GetComponent<Collider2D>();

        if (spriteRenderer != null)
        {
            originalMaterial = spriteRenderer.material;

            if (intactSprite != null)
            {
                spriteRenderer.sprite = intactSprite;
            }
        }
    }

    private void OnDisable()
    {
        if (spriteRenderer != null && originalMaterial != null)
        {
            spriteRenderer.material = originalMaterial;
        }
        flashCoroutine = null;
    }

    public void TakeDamage(float damage)
    {
        if (isExploded) return;

        currentHealth -= damage;

        if (currentHealth <= maxHealth * 0.5f && currentHealth > 0f)
        {
            if (damagedSprite != null && spriteRenderer != null)
            {
                spriteRenderer.sprite = damagedSprite;
            }
        }

        if (currentHealth <= 0f)
        {
            StartCoroutine(ExplodeSequence());
        }
        else
        {
            TriggerHurt();
        }
    }

    private void TriggerHurt()
    {
        if (anim != null && !string.IsNullOrEmpty(hurtAnimState))
        {
            anim.Play(hurtAnimState, 0, 0f);
        }

        if (flashMaterial != null && spriteRenderer != null)
        {
            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
            }
            flashCoroutine = StartCoroutine(FlashRoutine());
        }
    }

    private IEnumerator FlashRoutine()
    {
        spriteRenderer.material = flashMaterial;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.material = originalMaterial;
        flashCoroutine = null;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isExploded)
            TakeDamage(collisionDamage);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isExploded)
            TakeDamage(collisionDamage);
    }

    private IEnumerator ExplodeSequence()
    {
        isExploded = true;

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }
        if (spriteRenderer != null && originalMaterial != null)
        {
            spriteRenderer.material = originalMaterial;
        }

        if (fuseTime > 0f && spriteRenderer != null)
        {
            if (anim != null && !string.IsNullOrEmpty(hurtAnimState))
            {
                anim.Play(hurtAnimState, 0, 0f);
            }

            float flashDelay = fuseTime / (flashCount * 2f);
            for (int i = 0; i < flashCount; i++)
            {
                spriteRenderer.color = flashColor;
                yield return new WaitForSeconds(flashDelay);
                spriteRenderer.color = Color.white;
                yield return new WaitForSeconds(flashDelay);
            }
        }

        if (explosionPrefab != null)
        {
            Vector3 prefabOffset = new Vector3(
                explosionPrefab.transform.position.x,
                explosionPrefab.transform.position.y,
                0f
            );
            GameObject fx = Instantiate(explosionPrefab, transform.position + prefabOffset, Quaternion.identity);
            Destroy(fx, explosionLifetime);
        }

        Collider2D[] hitObjects = Physics2D.OverlapCircleAll(transform.position, explosionRadius, damageableLayers);
        foreach (Collider2D hit in hitObjects)
        {
            if (hit == propCollider || hit.CompareTag("Player")) continue;

            if (hit.TryGetComponent(out TrainingDummy dummy))
            {
                dummy.TakeHit(explosionDamage, false);
            }

            Health health = hit.GetComponentInParent<Health>();
            if (health != null)
            {
                health.TakeDamage(explosionDamage);
            }

            if (hit.TryGetComponent(out ExplosiveProp otherProp))
            {
                otherProp.TakeDamage(explosionDamage);
            }

            if (hit.TryGetComponent(out Rigidbody2D rb))
            {
                Vector2 direction = (hit.transform.position - transform.position).normalized;
                rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);
            }
        }

        if (propCollider != null) propCollider.enabled = false;

        if (destroyedSprite != null && spriteRenderer != null)
        {
            spriteRenderer.sprite = destroyedSprite;
            spriteRenderer.color = Color.white;
            spriteRenderer.sortingOrder = destroyedSortingOrder;
            Destroy(gameObject, destroyedLifetime);
        }
        else
        {
            if (spriteRenderer != null) spriteRenderer.enabled = false;
            Destroy(gameObject, 0.1f);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}