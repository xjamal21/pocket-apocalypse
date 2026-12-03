using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyChase : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;

    [Header("Crowd Separation")]
    [SerializeField] private float separationRadius = 1.2f;  // How close before they push apart
    [SerializeField] private float separationForce = 2.5f;   // How strongly they push apart
    [SerializeField] private LayerMask enemyLayer;           // Set to your 'Enemy' layer

    private Rigidbody2D rb;
    private Transform player;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // Automatically find the player when spawned
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void FixedUpdate()
    {
        if (player == null) return;

        // 1. Calculate direction toward the player
        Vector2 chaseDirection = ((Vector2)player.position - rb.position).normalized;

        // 2. Calculate push-away vector from nearby enemies
        Vector2 separationDirection = CalculateSeparation();

        // 3. Combine both directions and apply velocity
        Vector2 finalDirection = (chaseDirection + separationDirection * separationForce).normalized;
        rb.linearVelocity = finalDirection * moveSpeed; // Use 'rb.velocity' if on Unity 2022 or older
    }

    private Vector2 CalculateSeparation()
    {
        Vector2 separationVector = Vector2.zero;
        
        // Find all enemies within the separation radius
        Collider2D[] neighbors = Physics2D.OverlapCircleAll(rb.position, separationRadius, enemyLayer);

        foreach (Collider2D neighbor in neighbors)
        {
            // Skip ourselves
            if (neighbor.gameObject == gameObject) continue;

            // Vector pointing away from the nearby enemy
            Vector2 awayFromNeighbor = rb.position - (Vector2)neighbor.transform.position;
            float distance = awayFromNeighbor.magnitude;

            if (distance > 0)
            {
                // Push harder the closer they get
                separationVector += awayFromNeighbor.normalized / distance;
            }
        }

        return separationVector;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, separationRadius);
    }
}
