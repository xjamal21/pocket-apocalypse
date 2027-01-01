using UnityEngine;

public class BiteDashEffectHandler : MonoBehaviour
{
    [SerializeField] private BiteDashSpawner spawner;

    private void Awake()
    {
        if (spawner == null)
            spawner = GetComponent<BiteDashSpawner>();
    }

    private void OnEnable()
    {
        if (spawner != null)
            spawner.OnUpgradePurchased += HandleUpgradePurchased;
    }

    private void OnDisable()
    {
        if (spawner != null)
            spawner.OnUpgradePurchased -= HandleUpgradePurchased;
    }

    private void HandleUpgradePurchased(BiteDashUpgrade upgrade, int newLevel)
    {
        switch (upgrade.upgradeId)
        {
            case "magnet":
                CoinPickup.bonusMagnetRange += 10f;
                Debug.Log($"[Upgrade] Magnet Lv.{newLevel} -> bonus range: {CoinPickup.bonusMagnetRange}");
                break;
            case "auto_aim":
                AutoAimOverride.autoAimEnabled = true;
                Debug.Log("[Upgrade] Auto Aim enabled!");
                break;
            case "hitbox":
                if (HitboxTrimOverride.Instance != null)
                    HitboxTrimOverride.Instance.EnableTrim();
                break;
            default:
                Debug.LogWarning($"[Upgrade] No effect wired for upgradeId: '{upgrade.upgradeId}'");
                break;
        }
    }
}