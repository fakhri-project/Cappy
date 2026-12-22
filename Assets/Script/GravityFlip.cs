using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GravityFlip : MonoBehaviour
{
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void FlipGravity()
    {
        rb.gravityScale *= -1;

        rb.velocity = new Vector2(rb.velocity.x, 0);

        transform.rotation = Quaternion.Euler(
            0, 0, rb.gravityScale < 0 ? 180 : 0
        );
    }
}
