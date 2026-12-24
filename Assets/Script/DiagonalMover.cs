
using UnityEngine;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(Rigidbody2D))]
public class DiagonalMover : MonoBehaviour
{
    [SerializeField] private float angle = 45f;
    [SerializeField] private float distance = 3f;
    [SerializeField] private float speed = 2f;

    private Rigidbody2D rb;
    private Vector2 startPos;
    private Vector2 dir;
    private float t;

    public Vector2 PlatformVelocity { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        startPos = rb.position;
        UpdateDir();
    }

    void UpdateDir()
    {
        float rad = angle * Mathf.Deg2Rad;
        dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }

    void FixedUpdate()
    {
        UpdateDir();

        t += Time.fixedDeltaTime * speed;

        float offset = Mathf.PingPong(t, distance);

        Vector2 nextPos = startPos + dir * offset;

        PlatformVelocity =
            (nextPos - rb.position) / Time.fixedDeltaTime;

        rb.MovePosition(nextPos);
    }

    void OnDisable()
    {
        PlatformVelocity = Vector2.zero;
    }

    void OnDrawGizmosSelected()
    {
        Vector2 origin = Application.isPlaying
            ? startPos : (Vector2)transform.position;

        float rad = angle * Mathf.Deg2Rad;

        Vector2 d = new Vector2(
            Mathf.Cos(rad), Mathf.Sin(rad)
        );

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(origin, origin + d * distance);
        Gizmos.DrawWireSphere(origin + d * distance, 0.2f);
    }
}
