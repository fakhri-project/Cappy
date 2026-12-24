using UnityEngine;

public class CannonSpawner : MonoBehaviour
{
    public GameObject ballPrefab;
    public Transform spawnPoint;
    public Transform respawnPoint;
    public float spawnInterval = 3f;

    void OnEnable()
    {
        InvokeRepeating(nameof(SpawnBall), 1f, spawnInterval);
    }

    void OnDisable()
    {
        CancelInvoke();
    }

    void SpawnBall()
    {
        GameObject ball = Instantiate(
            ballPrefab,
            spawnPoint.position,
            Quaternion.identity
        );

        Hazard hazard = ball.GetComponent<Hazard>();

        if (hazard != null)
            hazard.SetRespawnPoint(respawnPoint);
    }
}