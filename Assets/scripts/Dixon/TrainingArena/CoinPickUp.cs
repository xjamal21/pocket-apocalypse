using System.Collections;
using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;
    [SerializeField] private float popDuration = 0.2f;
    [SerializeField] private float popArcHeight = 0.25f;

    private bool canCollect = true;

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
            
            Debug.Log($"+{coinValue} Coin");
            Destroy(gameObject);
        }
    }
}