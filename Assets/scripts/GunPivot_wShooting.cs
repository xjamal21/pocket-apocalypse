using UnityEngine;
using UnityEngine.InputSystem;

public class GunPivot_Shooting : MonoBehaviour
{
    [Header("Hierarchy References")]
    public Transform gunPivot;
    public SpriteRenderer gunSpriteRenderer;
    public Transform firePoint;
    public GameObject bulletPrefab;

    [Header("Weapon Settings")]
    public float bulletSpeed = 20f; // Speed at which the bullet travels
    public float fireRate = 0.12f; // Time in seconds between shots (lower = faster)

    [Header("Spread / Recoil Bloom")]
    [Range(0f, 45f)]
    public float maxSpreadAngle = 15f;        // Maximum degree cap
    public float spreadIncreasePerShot = 2f;  // How much spread adds per consecutive shot
    public float spreadRecoveryRate = 10f;    // How fast accuracy resets per second when not firing

    private Camera mainCam;
    private float nextFireTime = 0f; // Time when the next shot can be fired
    private float currentSpread = 0f; // Current spread angle, starts at 0 and increases with consecutive shots

    void Start()
    {
        mainCam = Camera.main;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        AimGunAtCursor();

        // Check if left mouse button is held down
        if (Mouse.current.leftButton.isPressed)
        {
            if (Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + fireRate;
            }
        }
        else
        {
            // Recover accuracy smoothly back to 0 when you release the trigger
            currentSpread = Mathf.MoveTowards(currentSpread, 0f, spreadRecoveryRate * Time.deltaTime);
        }
    }

    void AimGunAtCursor()
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = mainCam.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0f;

        Vector2 aimDirection = (mouseWorldPos - gunPivot.position).normalized;
        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;

        gunPivot.rotation = Quaternion.Euler(0f, 0f, angle);

        if (gunSpriteRenderer != null)
        {
            gunSpriteRenderer.flipY = (angle > 90f || angle < -90f);
        }
    }

    void Shoot()
    {
        // 1. Fire using the current spread (0 on the very first shot)
        float randomOffset = Random.Range(-currentSpread, currentSpread);
        Quaternion bulletRotation = firePoint.rotation * Quaternion.Euler(0f, 0f, randomOffset);
        Vector2 shootDirection = bulletRotation * Vector2.right;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, bulletRotation);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.linearVelocity = shootDirection * bulletSpeed;

        // 2. Increase spread for the next consecutive shot, clamped to maxSpreadAngle
        currentSpread = Mathf.Clamp(currentSpread + spreadIncreasePerShot, 0f, maxSpreadAngle);
    }
}
