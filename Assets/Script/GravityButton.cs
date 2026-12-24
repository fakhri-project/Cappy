using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GravityButton : MonoBehaviour
{
    public Sprite normalSprite;
    public Sprite darkSprite;

    [Header("Sound Effect")]
    public TrimAudio gravitySound;

    private SpriteRenderer sr;
    private GravityFlip player;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = normalSprite;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (player != null && Input.GetKeyDown(KeyCode.Z))
        {
            player.FlipGravity();

            // SFX tombol gravitasi
            if (gravitySound != null)
                gravitySound.PlayTrimmed();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        GravityFlip target = other.GetComponentInParent<GravityFlip>();

        if (target != null)
        {
            player = target;
            sr.sprite = darkSprite;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (player != null &&
            other.GetComponentInParent<GravityFlip>() == player)
        {
            player = null;
            sr.sprite = normalSprite;
        }
    }
}