using UnityEngine;

public class DoorInteraction : MonoBehaviour
{
    public GameObject doorOpen;
    public GameObject endingPanel;
    public TrimAudio doorSound;

    private SpriteRenderer doorClosed;
    private bool isNear = false;

    void Awake()
    {
        doorClosed = GetComponent<SpriteRenderer>();
        doorOpen.SetActive(false);
    }

    void Update()
    {
        if (isNear && Input.GetKeyDown(KeyCode.Z)
            && !endingPanel.activeSelf)
        {
            if (doorSound != null)
                doorSound.PlayTrimmed();

            endingPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerRespawn>() != null)
        {
            isNear = true;
            doorClosed.enabled = false;
            doorOpen.SetActive(true);

            if (doorSound != null)
                doorSound.PlayTrimmed();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerRespawn>() != null)
        {
            isNear = false;
            doorClosed.enabled = true;
            doorOpen.SetActive(false);
        }
    }
}