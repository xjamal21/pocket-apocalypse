using System.Collections;
using UnityEngine;

public class EnemySpawner2D : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float spawnMargin = 1.5f; // Distance outside camera edge (in world units)

    [Header("Overlap Prevention")]
    [SerializeField] private float checkRadius = 0.75f; // Should roughly match enemy collider size
    [SerializeField] private int maxSpawnAttempts = 10; // Prevents infinite loops if area is full
    [SerializeField] private LayerMask blockingLayers; // Select Enemy, Wall, or Obstacle layers

    [Header("Camera Reference")]
    [SerializeField] private Camera targetCamera;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    private void Start()
    {
        if (targetCamera != null && targetCamera.orthographic && enemyPrefab != null)
        {
            StartCoroutine(SpawnLoop());
        }
    }

    private IEnumerator SpawnLoop()
    {
        WaitForSeconds wait = new WaitForSeconds(spawnInterval);

        while (true)
        {
            SpawnOutsideCamera();
            yield return wait;
        }
    }

    private void SpawnOutsideCamera()
    {
        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            Vector2 candidatePos = GetRandomEdgePosition();

            if (!IsPositionOverlapping(candidatePos))
            {
                Instantiate(enemyPrefab, candidatePos, Quaternion.identity);
                return;
            }
        }
    }

    private Vector2 GetRandomEdgePosition()
    {
        float halfHeight = targetCamera.orthographicSize;
        float halfWidth = halfHeight * targetCamera.aspect;
        Vector3 camPos = targetCamera.transform.position;

        float minX = camPos.x - halfWidth - spawnMargin;
        float maxX = camPos.x + halfWidth + spawnMargin;
        float minY = camPos.y - halfHeight - spawnMargin;
        float maxY = camPos.y + halfHeight + spawnMargin;

        int side = Random.Range(0, 4);

        switch (side)
        {
            case 0: // Top
                return new Vector2(Random.Range(minX, maxX), maxY);
            case 1: // Bottom
                return new Vector2(Random.Range(minX, maxX), minY);
            case 2: // Left
                return new Vector2(minX, Random.Range(minY, maxY));
            default: // Right
                return new Vector2(maxX, Random.Range(minY, maxY));
        }
    }

    // Check if the position overlaps with any colliders in the blocking layers
    private bool IsPositionOverlapping(Vector2 position)
    {
        return Physics2D.OverlapCircle(position, checkRadius, blockingLayers) != null;
    }
}
