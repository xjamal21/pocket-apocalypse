using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject[] prefabsToSpawn;               // Array of prefabs that can be spawned
    [SerializeField] private float spawnInterval = 2f;                  // Time in seconds between spawns
    [SerializeField] private Vector2 spawnRange = new Vector2(5f, 5f);  // Defines the area around the spawner where objects can appear

    [Header("Anti-Overlap Settings")]
    [SerializeField] private float checkRadius = 1f; // Size of the empty space required
    [SerializeField] private LayerMask enemyLayer;   // Layer assigned to your enemy prefabs
    [SerializeField] private int maxAttempts = 10;   // Prevents infinite loops if area is full

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            SpawnObject();
        }
    }

    private void SpawnObject()
    {
        if (prefabsToSpawn.Length == 0) return;

        for (int i = 0; i < maxAttempts; i++)
        {
            // 1. Pick a random position
            float randomX = Random.Range(-spawnRange.x, spawnRange.x);
            float randomY = Random.Range(-spawnRange.y, spawnRange.y);
            Vector2 spawnPosition = (Vector2)transform.position + new Vector2(randomX, randomY);

            // 2. Check if any collider on the Enemy layer is inside the radius
            Collider2D hit = Physics2D.OverlapCircle(spawnPosition, checkRadius, enemyLayer);

            // 3. If hit is null, the spot is empty, spawn the enemy and exit the loop!
            if (hit == null)
            {
                int randomIndex = Random.Range(0, prefabsToSpawn.Length);
                Instantiate(prefabsToSpawn[randomIndex], spawnPosition, Quaternion.identity);
                return;
            }
        }

        // Optional: Logs a warning if all attempts were blocked
        Debug.LogWarning("Could not find an empty spot to spawn an enemy.");
    }

    // Draws the check radius in the Scene view to help visualize the spacing
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, checkRadius);
    }
}
