using UnityEngine;
using UnityEngine.InputSystem;

public class AutoAimOverride : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform gunPivot;

    [Header("Auto Aim Settings")]
    public static bool autoAimEnabled = false;
    [SerializeField] private float autoAimRange = 12f;

    private GunPivot_Shooting shooting;
    private float nextAutoFireTime = 0f;

    private void Awake()
    {
        shooting = GetComponent<GunPivot_Shooting>();

        if (gunPivot == null && shooting != null)
            gunPivot = shooting.gunPivot;
    }

    // Runs AFTER GunPivot_Shooting.Update(), so it cleanly overrides mouse aim
    private void LateUpdate()
    {
        if (!autoAimEnabled || gunPivot == null) return;

        Transform target = FindClosestEnemy();
        if (target == null) return; // No enemies in range -> keeps teammate's mouse aim

        // 1. Lock gun onto closest enemy
        Vector2 aimDirection = (target.position - gunPivot.position).normalized;
        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        gunPivot.rotation = Quaternion.Euler(0f, 0f, angle);

        // 2. Auto-shoot (skip if player is already holding left-click to avoid double-firing)
        bool playerIsHoldingFire = Mouse.current != null && Mouse.current.leftButton.isPressed;
        if (shooting != null && !playerIsHoldingFire && Time.time >= nextAutoFireTime)
        {
            AutoShoot();
            nextAutoFireTime = Time.time + shooting.fireRate;
        }
    }

    private void AutoShoot()
    {
        if (shooting.bulletPrefab == null || shooting.firePoint == null) return;

        Quaternion bulletRotation = shooting.firePoint.rotation;
        Vector2 shootDirection = bulletRotation * Vector2.right;

        GameObject bullet = Instantiate(shooting.bulletPrefab, shooting.firePoint.position, bulletRotation);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = shootDirection * shooting.bulletSpeed;
    }

    private Transform FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform closest = null;
        float closestDistSqr = autoAimRange * autoAimRange;

        foreach (GameObject enemy in enemies)
        {
            float distSqr = (enemy.transform.position - gunPivot.position).sqrMagnitude;
            if (distSqr < closestDistSqr)
            {
                closestDistSqr = distSqr;
                closest = enemy.transform;
            }
        }

        return closest;
    }

    private void OnDrawGizmosSelected()
    {
        if (gunPivot == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(gunPivot.position, autoAimRange);
    }

    public static void ResetAutoAim()
    {
        autoAimEnabled = false;
    }
}