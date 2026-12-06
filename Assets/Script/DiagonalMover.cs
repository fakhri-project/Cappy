using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class DiagonalMover : MonoBehaviour
{
    [SerializeField] private float angle = 45f;      // arah gerak (derajat), lihat tabel di bawah
    [SerializeField] private float distance = 3f;    // jarak maksimal dari titik awal
    [SerializeField] private float speed = 2f;       // kecepatan

    private Rigidbody2D rb;
    private Vector2 startPos;
    private Vector2 dir;
    private float t;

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
        UpdateDir(); // biar angle bisa diubah pas Play buat ngetes
        t += Time.fixedDeltaTime * speed;
        float offset = Mathf.PingPong(t, distance);
        rb.MovePosition(startPos + dir * offset);
    }

    // garis kuning di Scene view = jalur klepon, buat ngepasin distance
    void OnDrawGizmosSelected()
    {
        Vector2 origin = Application.isPlaying ? startPos : (Vector2)transform.position;
        float rad = angle * Mathf.Deg2Rad;
        Vector2 d = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(origin, origin + d * distance);
        Gizmos.DrawWireSphere(origin + d * distance, 0.2f);
    }
}