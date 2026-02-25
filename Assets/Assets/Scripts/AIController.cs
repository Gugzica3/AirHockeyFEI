using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AIController : MonoBehaviour
{
    [Header("References")]
    public Transform puck;
    public Transform boundsMin;
    public Transform boundsMax;

    [Header("Split Axis")]
    public bool cameraRotated90 = false;

    [Header("AI Behaviour")]
    public float moveSpeed = 5f;
    public float rushSpeed = 9f;
    public float strikeOffset = 1.0f;
    public float strikeReadyDistance = 0.4f;
    [Range(0f, 1f)]
    public float aimBias = 0.5f;

    [Header("Paddle Radius")]
    public float paddleRadius = 0.45f;

    private Rigidbody2D rb;
    private bool isRushing = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void FixedUpdate()
    {
        if (puck == null || boundsMin == null || boundsMax == null) return;

        float left   = Mathf.Min(boundsMin.position.x, boundsMax.position.x) + paddleRadius;
        float right  = Mathf.Max(boundsMin.position.x, boundsMax.position.x) - paddleRadius;
        float bottom = Mathf.Min(boundsMin.position.y, boundsMax.position.y) + paddleRadius;
        float top    = Mathf.Max(boundsMin.position.y, boundsMax.position.y) - paddleRadius;
        float cx     = (left + right) / 2f;
        float cy     = (bottom + top) / 2f;

        Vector2 target;
        float speed;

        if (cameraRotated90)
        {
            float aiMax    = cx - paddleRadius;
            float aiCenter = (left + aiMax) / 2f;
            bool puckInAIHalf = puck.position.x < cx;

            if (puckInAIHalf)
            {
                float aimY        = Mathf.Lerp(puck.position.y, cy, aimBias);
                float strikeX     = Mathf.Clamp(puck.position.x - strikeOffset, left, aiMax);
                float strikeY     = Mathf.Clamp(aimY, bottom, top);
                Vector2 strikePos = new Vector2(strikeX, strikeY);

                float distToStrike = Vector2.Distance(rb.position, strikePos);

                float wallMargin   = (top - bottom) * 0.25f;
                bool puckNearWall  = puck.position.y < bottom + wallMargin ||
                                     puck.position.y > top   - wallMargin;

                if (puckNearWall)
                {
                    isRushing = false;
                    target    = new Vector2(aiCenter, cy);
                    speed     = moveSpeed * 0.8f;
                }
                else
                {
                    if (!isRushing && distToStrike < strikeReadyDistance)
                        isRushing = true;

                    if (isRushing)
                    {
                        float safeY = Mathf.Lerp(puck.position.y, cy, 0.3f);
                        target = new Vector2(
                            Mathf.Clamp(puck.position.x, left, aiMax),
                            Mathf.Clamp(safeY, bottom, top)
                        );
                        speed = rushSpeed;
                        if (!puckInAIHalf) isRushing = false;
                    }
                    else
                    {
                        target = strikePos;
                        speed  = moveSpeed;
                    }
                }
            }
            else
            {
                isRushing = false;
                target    = new Vector2(aiCenter, cy);
                speed     = moveSpeed;
            }
        }
        else
        {
            float aiMin    = cy + paddleRadius;
            float aiCenter = (aiMin + top) / 2f;
            bool puckInAIHalf = puck.position.y > cy;

            if (puckInAIHalf)
            {
                float aimX        = Mathf.Lerp(puck.position.x, cx, aimBias);
                float strikeY     = Mathf.Clamp(puck.position.y + strikeOffset, aiMin, top);
                float strikeX     = Mathf.Clamp(aimX, left, right);
                Vector2 strikePos = new Vector2(strikeX, strikeY);

                float distToStrike = Vector2.Distance(rb.position, strikePos);

                if (!isRushing && distToStrike < strikeReadyDistance)
                    isRushing = true;

                if (isRushing)
                {
                    target = new Vector2(
                        Mathf.Clamp(puck.position.x, left, right),
                        Mathf.Clamp(puck.position.y, aiMin, top)
                    );
                    speed = rushSpeed;
                    if (!puckInAIHalf) isRushing = false;
                }
                else
                {
                    target = strikePos;
                    speed  = moveSpeed;
                }
            }
            else
            {
                isRushing = false;
                target    = new Vector2(cx, aiCenter);
                speed     = moveSpeed;
            }
        }

        Vector2 newPos = Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);
    }
}
