using UnityEngine;

public class Bullet2D : MonoBehaviour
{
    [Header("Range Settings")]
    public float maxDistance = 15f; // Distance in Unity units before bullet disappears

    private Vector2 spawnPosition; 

    void Start()
    {
        // Save the exact position where the bullet was fired from
        spawnPosition = transform.position;
    }

    void Update()
    {
        // Check how far the bullet has traveled from its spawn point
        float distanceTraveled = Vector2.Distance(spawnPosition, transform.position);

        if (distanceTraveled >= maxDistance)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        // Bullet ignores the player
        if (hitInfo.CompareTag("Player")) return;

        // If it hits an Enemy, destroy the enemy!
        if (hitInfo.CompareTag("Enemy"))
        {
            Destroy(hitInfo.gameObject);
        }

        // Destroy the bullet on impact (whether it hit an enemy or a wall)
        Destroy(gameObject);
    }
}
