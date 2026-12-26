using UnityEngine;

public class PropRespawner : MonoBehaviour
{
    [Header("Prop Setup")]
    [SerializeField] private GameObject propPrefab;
    [Tooltip("Leave empty to respawn a single prop right at this GameObject's position.")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField, Min(0f)] private float respawnDelay = 5f;

    private Transform[] activePoints;
    private GameObject[] instances;
    private float[] timers;
    private bool[] waitingToRespawn;

    private void Awake()
    {
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            activePoints = spawnPoints;
        }
        else
        {
            activePoints = new Transform[] { transform };
        }

        instances = new GameObject[activePoints.Length];
        timers = new float[activePoints.Length];
        waitingToRespawn = new bool[activePoints.Length];
    }

    private void Start()
    {
        RespawnAll();
    }

    private void Update()
    {
        if (propPrefab == null) return;

        for (int i = 0; i < activePoints.Length; i++)
        {
            if (activePoints[i] == null) continue;

            // Works whether DestructibleProp calls Destroy() or SetActive(false)
            bool isMissing = instances[i] == null || !instances[i].activeInHierarchy;

            if (isMissing)
            {
                if (!waitingToRespawn[i])
                {
                    waitingToRespawn[i] = true;
                    timers[i] = respawnDelay;
                }
                else
                {
                    timers[i] -= Time.deltaTime;
                    if (timers[i] <= 0f)
                    {
                        SpawnAt(i);
                    }
                }
            }
        }
    }

    // Hook this up to a UI Button later if you also want an instant manual reset
    public void RespawnAll()
    {
        if (propPrefab == null) return;

        for (int i = 0; i < activePoints.Length; i++)
        {
            SpawnAt(i);
        }
    }

    private void SpawnAt(int index)
    {
        if (propPrefab == null || activePoints[index] == null) return;

        if (instances[index] != null)
        {
            Destroy(instances[index]);
        }

        Transform point = activePoints[index];
        instances[index] = Instantiate(propPrefab, point.position, point.rotation);
        waitingToRespawn[index] = false;
        timers[index] = 0f;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.99f, 0.55f, 0.02f, 0.85f);

        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            foreach (Transform point in spawnPoints)
            {
                if (point != null) Gizmos.DrawWireCube(point.position, new Vector3(0.8f, 0.8f, 0f));
            }
        }
        else
        {
            Gizmos.DrawWireCube(transform.position, new Vector3(0.8f, 0.8f, 0f));
        }
    }
}