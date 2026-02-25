using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Table Bounds Anchors")]
    public Transform boundsMin;
    public Transform boundsMax;

    [Header("Split Axis")]
    public bool cameraRotated90 = false;

    [Header("Paddle Radius")]
    public float paddleRadius = 0.45f;

    private Rigidbody2D rb;
    private Camera mainCamera;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void FixedUpdate()
    {
        if (boundsMin == null || boundsMax == null) return;

        Vector3 mouseScreen = Input.mousePosition;
        mouseScreen.z = Mathf.Abs(mainCamera.transform.position.z);
        Vector3 mouse = mainCamera.ScreenToWorldPoint(mouseScreen);

        float left   = Mathf.Min(boundsMin.position.x, boundsMax.position.x) + paddleRadius;
        float right  = Mathf.Max(boundsMin.position.x, boundsMax.position.x) - paddleRadius;
        float bottom = Mathf.Min(boundsMin.position.y, boundsMax.position.y) + paddleRadius;
        float top    = Mathf.Max(boundsMin.position.y, boundsMax.position.y) - paddleRadius;
        float cx     = (left + right) / 2f;
        float cy     = (bottom + top) / 2f;

        float targetX, targetY;

        if (cameraRotated90)
        {
            targetX = Mathf.Clamp(mouse.x, cx + paddleRadius, right);
            targetY = Mathf.Clamp(mouse.y, bottom, top);
        }
        else
        {
            targetX = Mathf.Clamp(mouse.x, left, right);
            targetY = Mathf.Clamp(mouse.y, bottom, cy - paddleRadius);
        }

        rb.MovePosition(new Vector2(targetX, targetY));
    }
}
