using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BouncyFlower : MonoBehaviour
{
    [Header("Bounce Settings")]
    public float normalBounceForce = 15f;
    public float highBounceForce = 40f;

    void OnTriggerStay2D(Collider2D other)
    {
        Rigidbody2D rb = other.attachedRigidbody;

        if (rb == null) return;

        CharacterMovement player =
            rb.GetComponent<CharacterMovement>();

        if (player == null) return;

        // Hanya memantul ketika turun atau diam
        if (rb.velocity.y <= 0f)
        {
            float bounceForce = Input.GetKey(KeyCode.Space)
                ? highBounceForce
                : normalBounceForce;

            rb.velocity = new Vector2(
                rb.velocity.x,
                bounceForce
            );
        }
    }
}
