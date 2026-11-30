using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject[] prefabsToSpawn; // Array allows multiple types
    [SerializeField] private float spawnInterval = 2f;    // Time in seconds between spawns

    [Header("Random Offset (Optional)")]
    [SerializeField] private Vector2 spawnRange = Vector2.zero; // Set X or Y > 0 for random spread

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        // Loops infinitely while the spawner is active
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            SpawnObject();
        }
    }

    private void SpawnObject()
    {
        if (prefabsToSpawn.Length == 0) return;

        // 1. Pick a random prefab from the list
        int randomIndex = Random.Range(0, prefabsToSpawn.Length);
        GameObject selectedPrefab = prefabsToSpawn[randomIndex];

        // 2. Calculate a random position around the spawner
        float randomX = Random.Range(-spawnRange.x, spawnRange.x);
        float randomY = Random.Range(-spawnRange.y, spawnRange.y);
        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        // 3. Create the object in the scene
        Instantiate(selectedPrefab, spawnPosition, Quaternion.identity);
    }
}
