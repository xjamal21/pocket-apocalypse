using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TrainingDummy : MonoBehaviour
{
    [Header("Hit Flash Settings")]
    [SerializeField] private Material flashMaterial;
    [SerializeField] private float flashDuration = 0.06f;

    [Header("DPS Display")]
    [SerializeField] private TMP_Text dpsText;
    [SerializeField] private float dpsWindow = 3f;
    [SerializeField] private float autoResetDelay = 5f;
    [SerializeField] private float refreshInterval = 0.1f;

    [Header("Collision Hit Fallback")]
    [Tooltip("Keep ON until your weapon/projectile script calls TakeHit() directly.")]
    [SerializeField] private bool autoHitOnCollision = true;
    [SerializeField] private float testHitDamage = 10f;

    private struct HitEntry
    {
        public float time;
        public float damage;

        public HitEntry(float time, float damage)
        {
            this.time = time;
            this.damage = damage;
        }
    }

    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Material originalMaterial;
    private Coroutine flashCoroutine;

    private readonly Queue<HitEntry> recentHits = new Queue<HitEntry>();
    private float windowDamage;
    private float totalDamage;
    private float lastHit;
    private bool lastHitWasCrit;
    private float maxHit;
    private float sessionStartTime;
    private float lastHitTime;
    private float nextRefreshTime;
    private bool isDirty = true;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalMaterial = spriteRenderer.material;
        }
    }

    private void Start()
    {
        UpdateDisplay(0f);
    }

    private void OnDisable()
    {
        if (spriteRenderer != null && originalMaterial != null)
        {
            spriteRenderer.material = originalMaterial;
        }
        flashCoroutine = null;
    }

    private void Update()
    {
        float cutoff = Time.time - dpsWindow;
        while (recentHits.Count > 0 && recentHits.Peek().time <= cutoff)
        {
            windowDamage -= recentHits.Dequeue().damage;
            isDirty = true;
        }

        if (recentHits.Count == 0 || windowDamage < 0.001f)
        {
            windowDamage = 0f;
        }

        if (autoResetDelay > 0f && totalDamage > 0f && Time.time - lastHitTime >= autoResetDelay)
        {
            ResetStats();
            return;
        }

        bool active = recentHits.Count > 0;
        if ((active || isDirty) && Time.time >= nextRefreshTime)
        {
            float dps = 0f;
            if (active)
            {
                float elapsed = Mathf.Clamp(Time.time - sessionStartTime, 1f, dpsWindow);
                dps = windowDamage / elapsed;
            }

            UpdateDisplay(dps);
            nextRefreshTime = Time.time + refreshInterval;
            isDirty = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!autoHitOnCollision || other.CompareTag("Player")) return;
        TakeHit(testHitDamage, false);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!autoHitOnCollision || collision.gameObject.CompareTag("Player")) return;
        TakeHit(testHitDamage, false);
    }

    public void TakeHit(float damage = 0f, bool isCrit = false)
    {
        TriggerHurt();

        if (damage > 0f)
        {
            RecordDamage(damage, isCrit);
        }
    }

    private void TriggerHurt()
    {
        if (anim != null)
        {
            anim.Play("Dummy_Hurt", 0, 0f);
        }

        if (flashMaterial != null && spriteRenderer != null)
        {
            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
            }
            flashCoroutine = StartCoroutine(FlashRoutine());
        }
    }

    private IEnumerator FlashRoutine()
    {
        spriteRenderer.material = flashMaterial;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.material = originalMaterial;
        flashCoroutine = null;
    }

    private void RecordDamage(float damage, bool isCrit)
    {
        float now = Time.time;
        if (recentHits.Count == 0)
        {
            sessionStartTime = now;
        }

        recentHits.Enqueue(new HitEntry(now, damage));
        windowDamage += damage;
        totalDamage += damage;
        lastHit = damage;
        lastHitWasCrit = isCrit;
        lastHitTime = now;

        if (damage > maxHit)
        {
            maxHit = damage;
        }

        isDirty = true;
    }

    public void ResetStats()
    {
        recentHits.Clear();
        windowDamage = 0f;
        totalDamage = 0f;
        lastHit = 0f;
        lastHitWasCrit = false;
        maxHit = 0f;
        isDirty = false;
        UpdateDisplay(0f);
    }

    private void UpdateDisplay(float currentDps)
    {
        if (dpsText == null) return;

        string critTag = lastHitWasCrit ? " <color=#FEF096>CRIT</color>" : "";
        dpsText.text =
            $"DPS: {currentDps:F1}\n" +
            $"Last: {lastHit:F0}{critTag}\n" +
            $"Max: {maxHit:F0}\n" +
            $"Total: {totalDamage:F0}";
    }
}