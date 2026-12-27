using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SimpleHoldLever : MonoBehaviour
{
    [Header("Hold-to-Interact Settings")]
    public KeyCode interactKey = KeyCode.E;
    public float holdTime = 1.0f;
    public bool canToggleOff = false;
    public float cooldownDuration = 1.5f;

    [Header("UI Prompt")]
    public GameObject prompt;
    public Image ring;

    [Header("Lever Events")]
    public UnityEvent onLeverActivated;   // Fires when turning ON (swap to lever_1)
    public UnityEvent onLeverDeactivated; // Fires when turning OFF (swap back to lever_0)

    private float timer = 0f;
    private float cooldownTimer = 0f;
    private bool inRange = false;
    private bool isOn = false;

    private bool IsOnCooldown => cooldownTimer > 0f;

    void Start()
    {
        if (ring != null) ring.fillAmount = 0f;
        if (prompt != null) prompt.SetActive(false);
    }

    void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f)
            {
                cooldownTimer = 0f;
                if (inRange && (!isOn || canToggleOff) && prompt != null)
                    prompt.SetActive(true);
            }
            return;
        }

        if (!inRange) return;
        if (isOn && !canToggleOff) return;

        if (Input.GetKey(interactKey))
        {
            timer += Time.deltaTime;
            if (ring != null)
                ring.fillAmount = Mathf.Clamp01(timer / holdTime);

            if (timer >= holdTime)
            {
                timer = 0f;
                if (ring != null) ring.fillAmount = 0f;

                isOn = !isOn;
                if (isOn)
                    onLeverActivated?.Invoke();
                else
                    onLeverDeactivated?.Invoke();

                if (cooldownDuration > 0f)
                {
                    cooldownTimer = cooldownDuration;
                    if (prompt != null) prompt.SetActive(false);
                }
            }
        }
        else
        {
            timer = 0f;
            if (ring != null) ring.fillAmount = 0f;
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.CompareTag("Player")) return;
        if (isOn && !canToggleOff) return;

        inRange = true;
        if (!IsOnCooldown && prompt != null)
            prompt.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (!col.CompareTag("Player")) return;

        inRange = false;
        timer = 0f;
        if (ring != null) ring.fillAmount = 0f;
        if (prompt != null) prompt.SetActive(false);
    }
}