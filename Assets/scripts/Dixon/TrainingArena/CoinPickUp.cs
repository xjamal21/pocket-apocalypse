using System.Collections;
using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;
    [SerializeField] private float popDuration = 0.2f;
    [SerializeField] private float popArcHeight = 0.25f;

    [Header("Magnet Settings")]
    [SerializeField] private float baseMagnetRange = 2.5f;
    [SerializeField] private float magnetRange = 2.5f;   // Increase this for bigger pickup range
    [SerializeField] private float magnetSpeed = 8f;     // How fast it flies to the player

    private bool canCollect = true;
    public static float bonusMagnetRange = 0f;
    private float CurrentMagnetRange => baseMagnetRange + bonusMagnetRange;
    private Transform player;

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    private void Update()
    {
        if (!canCollect || player == null) return;

        float dist = Vector2.Distance(transform.position, player.position);
        if (dist <= CurrentMagnetRange)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                magnetSpeed * Time.deltaTime
            );
        }
    }

    public void PopTo(Vector3 targetPosition)
    {
        StartCoroutine(PopRoutine(transform.position, targetPosition));
    }

    private IEnumerator PopRoutine(Vector3 startPos, Vector3 endPos)
    {
        canCollect = false;
        float elapsed = 0f;

        while (elapsed < popDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / popDuration);

            Vector3 current = Vector3.Lerp(startPos, endPos, t);
            current.y += Mathf.Sin(t * Mathf.PI) * popArcHeight;
            transform.position = current;

            yield return null;
        }

        transform.position = endPos;
        canCollect = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!canCollect) return;

        if (other.CompareTag("Player"))
        {
            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.AddGold(coinValue);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, magnetRange);
    }
}