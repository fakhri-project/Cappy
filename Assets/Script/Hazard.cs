using UnityEngine;

public class Hazard : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;

    public void SetRespawnPoint(Transform point)
    {
        respawnPoint = point;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerRespawn player = other.GetComponentInParent<PlayerRespawn>();

        if (player != null && respawnPoint != null)
            player.Respawn(respawnPoint.position);
    }
}