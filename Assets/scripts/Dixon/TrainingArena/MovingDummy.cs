using UnityEngine;

public class MovingTarget : MonoBehaviour
{
    [Header("Path")]
    [Tooltip("Distance and direction to travel from the starting position.")]
    [SerializeField] private Vector2 moveOffset = new Vector2(0f, 3f);
    [SerializeField, Min(0f)] private float speed = 2.5f;
    [SerializeField, Min(0f)] private float pauseAtEnds = 0.2f;
    [SerializeField] private bool smoothTurn = false;

    [Header("Visuals")]
    [Tooltip("Uses flipX instead of localScale so child DPSCanvas text stays readable.")]
    [SerializeField] private bool flipSpriteToFaceMove = true;

    private Vector3 startPos;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private float t;
    private int direction = 1;
    private float pauseTimer;

    private bool UsePhysicsStep => rb != null && rb.bodyType != RigidbodyType2D.Static;

    private void Awake()
    {
        startPos = transform.position;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateFacing();
    }

    private void Update()
    {
        if (!UsePhysicsStep) MoveStep(Time.deltaTime);
    }

    private void FixedUpdate()
    {
        if (UsePhysicsStep) MoveStep(Time.fixedDeltaTime);
    }

    private void MoveStep(float dt)
    {
        if (pauseTimer > 0f)
        {
            pauseTimer -= dt;
            if (pauseTimer <= 0f) UpdateFacing();
            return;
        }

        float distance = moveOffset.magnitude;
        if (distance < 0.001f || speed <= 0f) return;

        t += direction * (speed / distance) * dt;

        if (t >= 1f)
        {
            t = 1f;
            direction = -1;
            pauseTimer = pauseAtEnds;
            if (pauseAtEnds <= 0f) UpdateFacing();
        }
        else if (t <= 0f)
        {
            t = 0f;
            direction = 1;
            pauseTimer = pauseAtEnds;
            if (pauseAtEnds <= 0f) UpdateFacing();
        }

        float progress = smoothTurn ? Mathf.SmoothStep(0f, 1f, t) : t;
        Vector3 nextPos = startPos + (Vector3)(moveOffset * progress);

        if (UsePhysicsStep)
        {
            rb.MovePosition(nextPos);
        }
        else
        {
            transform.position = nextPos;
        }
    }

    private void UpdateFacing()
    {
        if (!flipSpriteToFaceMove || spriteRenderer == null) return;
        if (Mathf.Abs(moveOffset.x) > 0.01f)
        {
            spriteRenderer.flipX = (direction * moveOffset.x) < 0f;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = Application.isPlaying ? startPos : transform.position;
        Vector3 end = origin + (Vector3)moveOffset;

        Gizmos.color = new Color(0f, 0.9f, 1f, 0.9f);
        Gizmos.DrawLine(origin, end);
        Gizmos.DrawWireSphere(origin, 0.15f);
        Gizmos.DrawWireSphere(end, 0.15f);
    }
}