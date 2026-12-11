using UnityEngine;

public class NextLevelTrigger : MonoBehaviour
{
    [Header("Normal level transition")]
    [SerializeField] private GameObject currentLevel;
    [SerializeField] private GameObject nextLevel;
    [SerializeField] private Transform nextSpawn;

    [Header("Last level only")]
    [SerializeField] private GameObject endingCanvas;
    [SerializeField] private bool hideCurrentLevelOnEnding = false;

    private bool used;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;

        PlayerRespawn player = other.GetComponentInParent<PlayerRespawn>();
        if (player == null) return;

        used = true;

        // Last level: no next level, so show the ending
        if (nextLevel == null)
        {
            if (endingCanvas != null)
                endingCanvas.SetActive(true);
            else
                Debug.LogWarning("No Next Level and no Ending Canvas assigned on " + name);

            if (hideCurrentLevelOnEnding && currentLevel != null)
                currentLevel.SetActive(false);

            Time.timeScale = 0f; // freeze the game
            return;
        }

        // Normal level transition
        nextLevel.SetActive(true);
        player.Respawn(nextSpawn.position);
        currentLevel.SetActive(false);
    }
}