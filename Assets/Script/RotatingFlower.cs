using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class RotatingFlower : MonoBehaviour
{
    public float rotationSpeed = 90f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        rb.MoveRotation(
            rb.rotation + rotationSpeed * Time.fixedDeltaTime
        );
    }
}
