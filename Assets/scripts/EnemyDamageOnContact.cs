using UnityEngine;

public class EnemyDamageOnContact : MonoBehaviour
{
    public float contactDamage = 10f;

    // Option A: Use this if Collider2D has "Is Trigger" checked
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            DamagePlayer(collision.gameObject);
        }
    }

    // Option B: Use this if Collider2D is solid ("Is Trigger" unchecked)
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            DamagePlayer(collision.gameObject);
        }
    }

    private void DamagePlayer(GameObject player)
    {
        Health playerHealth = player.GetComponent<Health>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(contactDamage);
        }
    }
}
