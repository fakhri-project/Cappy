using UnityEngine;

public class TrimAudio : MonoBehaviour
{
    public AudioSource audioSource;
    public float startTime = 0f;
    public float endTime = 1f;

    public void PlayTrimmed()
    {
        audioSource.time = startTime;
        audioSource.Play();
    }

    void Update()
    {
        if (audioSource.isPlaying &&
            audioSource.time >= endTime)
        {
            audioSource.Stop();
        }
    }
}