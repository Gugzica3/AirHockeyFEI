using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(AudioSource))]
public class PuckController : MonoBehaviour
{
    [Header("Speed Settings")]
    public float speed = 8f;

    [Header("Launch")]
    public Vector2 startDirection = new Vector2(1f, 1f);

    [Header("Anti-Stuck")]
    public float minSpeed = 1f;
    public float stuckTimeout = 0.5f;

    private Rigidbody2D rb;
    private AudioSource audioSource;
    private Vector2 startPosition;
    private float stuckTimer = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        startPosition = transform.position;
    }

    void Start() => Launch();

    public void Launch()
    {
        stuckTimer = 0f;
        Vector2 dir = startDirection.normalized;
        if (Mathf.Abs(dir.x) < 0.2f) dir.x = 0.3f;
        if (Mathf.Abs(dir.y) < 0.2f) dir.y = 0.3f;
        rb.linearVelocity = dir.normalized * speed;
    }

    public void ResetPuck()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = startPosition;
        startDirection = new Vector2(Random.Range(-1f, 1f), startDirection.y * -1f);
        Invoke(nameof(Launch), 1.5f);
    }

    void FixedUpdate()
    {
        float mag = rb.linearVelocity.magnitude;
        if (mag < minSpeed)
        {
            stuckTimer += Time.fixedDeltaTime;
            if (stuckTimer >= stuckTimeout)
            {
                rb.linearVelocity = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized * speed;
                stuckTimer = 0f;
            }
        }
        else
        {
            stuckTimer = 0f;
            rb.linearVelocity = rb.linearVelocity.normalized * speed;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (audioSource != null && audioSource.clip != null)
            audioSource.PlayOneShot(audioSource.clip);
    }
}
