using UnityEngine;

public class PaperInteraction : MonoBehaviour
{
    public GameObject paperGold;
    public GameObject paperPanel;
    public GameObject door;
    public TrimAudio paperSound;

    private bool isNear = false;

    void Update()
    {
        if (isNear && Input.GetKeyDown(KeyCode.Z)
            && !paperPanel.activeSelf)
        {
            if (paperSound != null)
                paperSound.PlayTrimmed();

            paperPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerRespawn>() != null)
        {
            isNear = true;
            paperGold.SetActive(true);

            if (paperSound != null)
                paperSound.PlayTrimmed();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerRespawn>() != null)
        {
            isNear = false;
            paperGold.SetActive(false);
        }
    }

    public void ClosePaper()
    {
        paperPanel.SetActive(false);
        Time.timeScale = 1f;
        door.SetActive(true);
        gameObject.SetActive(false);
    }
}