using UnityEngine;
using UnityEngine.UI; // Required for UI Slider

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    [Header("UI Reference")]
    [SerializeField] private Slider healthSlider;

    private EnemyReward enemyReward;
    private bool isDead = false;

    [SerializeField] private Vector3 barOffset = new Vector3(0f, 1.2f, 0f);

    private void LateUpdate()
    {
        if (healthSlider != null)
        {
            healthSlider.transform.rotation = Quaternion.identity; // Keep the health bar upright
            healthSlider.transform.position = transform.position + barOffset;
        }
    }

    private void Awake()
    {
        enemyReward = GetComponent<EnemyReward>();
        currentHealth = maxHealth;

        // Initialize the slider
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // Update the health bar UI
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // Trigger EnemyReward on the same GameObject (handles CurrencyManager + GameManager stats)
        if (TryGetComponent(out EnemyReward reward))
        {
            reward.GrantGoldReward();
        }
        else if (GameManager.Instance != null)
        {
            // Fallback: still count the kill even if this enemy has no EnemyReward component
            GameManager.Instance.AddKill(0);
        }

        Destroy(gameObject);
    }
}
