using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrackableRock : MonoBehaviour
{
    public Sprite crackedSprite;
    public GameObject breakEffect;

    SpriteRenderer sr;
    int hitStage = 0;
    int lastRollId = -1;

    void Awake() => sr = GetComponent<SpriteRenderer>();

    void OnCollisionEnter2D(Collision2D col)
    {
        var player = col.collider.GetComponentInParent<CharacterMovement>();
        if (player == null || !player.isCappy || !player.isRolling) return;

        // 1 roll cuma dihitung 1 kali
        if (player.rollId == lastRollId) return;
        lastRollId = player.rollId;

        hitStage++;

        if (hitStage == 1)
        {
            sr.sprite = crackedSprite;
        }
        else
        {
            if (breakEffect) Instantiate(breakEffect, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}