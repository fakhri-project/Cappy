using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleBall : MonoBehaviour
{
    public float moveSpeed = 20f;
    public float lifeTime = 5f;
    public bool moveLeft = true;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        Vector3 direction = moveLeft
            ? Vector3.left
            : Vector3.right;

        transform.position +=
            direction * moveSpeed * Time.deltaTime;
    }
}
