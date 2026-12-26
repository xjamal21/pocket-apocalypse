using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Immunity Settings")]
    public float invincibilityDuration = 1f;
    private float invincibilityTimer = 0f;

    [Header("UI Reference")]
    public Slider hpSlider; // Changed from Image to Slider

    void Start()
    {
        currentHealth = maxHealth;
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHealth;
            hpSlider.value = currentHealth;
        }
    }

    void Update()
    {
        if (invincibilityTimer > 0f)
        {
            invincibilityTimer -= Time.deltaTime;
        }
    }

    public GameManager gameManager; // Reference to the GameManager script
    public void TakeDamage(float damage)
    {
        if (invincibilityTimer > 0f) return;

        currentHealth = Mathf.Clamp(currentHealth - damage, 0f, maxHealth);
        invincibilityTimer = invincibilityDuration;

        if (hpSlider != null)
        {
            hpSlider.value = currentHealth;
        }

        if (currentHealth <= 0f)
        {
            gameManager.TriggerDeathScreen(); // Call the death screen method from GameManager
        }
    }
}
