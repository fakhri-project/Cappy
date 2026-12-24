using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 20f;
    [HideInInspector] public bool isCappy = false;

    [Header("Sound Effects")]
    public TrimAudio jumpSound;
    public TrimAudio walkSound;

    [Header("Roll (khusus Cappy)")]
    public KeyCode rollKey = KeyCode.LeftShift;
    public float rollSpeed = 8f;
    public float rollDuration = 0.4f;
    public float rollCooldown = 0.6f;

    [HideInInspector] public bool isRolling = false;
    [HideInInspector] public int rollId = 0;
    private float rollTimer;
    private float nextRollTime;
    private float rollDir = 1f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float moveInput;
    private bool isGrounded;
    private float facingDirection = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        facingDirection = spriteRenderer.flipX ? -1f : 1f;

        if (rb.gravityScale < 0)
            facingDirection *= -1f;
    }

    void Update()
    {
        // Berhenti ketika gameplay dijeda
        if (Time.timeScale == 0f)
        {
            StopWalkSound();
            return;
        }

        // Input kanan dan kiri
        moveInput = Input.GetAxisRaw("Horizontal");

        // Deteksi gravitasi terbalik
        bool gravityFlipped = rb.gravityScale < 0;

        // Ground Check
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(
                groundCheck.position,
                groundCheckRadius,
                groundLayer
            );
        }

        // Mengatur animasi
        animator.SetFloat("Speed", Mathf.Abs(moveInput));
        animator.SetBool("IsGrounded", isGrounded);

        // Arah hadap karakter
        if (!isRolling)
        {
            if (moveInput > 0)
                facingDirection = 1f;
            else if (moveInput < 0)
                facingDirection = -1f;
        }

        // Reflect sesuai arah gravitasi
        spriteRenderer.flipX = gravityFlipped
            ? facingDirection > 0
            : facingDirection < 0;

        // === ROLL ===
        if (isRolling)
        {
            StopWalkSound();

            rollTimer -= Time.deltaTime;

            if (rollTimer <= 0f)
            {
                isRolling = false;
                animator.SetBool("IsRolling", false);
                nextRollTime = Time.time + rollCooldown;
            }

            return;
        }

        if (isCappy && isGrounded &&
            Input.GetKeyDown(rollKey) &&
            Time.time >= nextRollTime)
        {
            isRolling = true;
            rollId++;
            rollTimer = rollDuration;

            rollDir = facingDirection;

            animator.SetBool("IsRolling", true);

            StopWalkSound();
            return;
        }

        // Melompat sesuai arah gravitasi
        if (Input.GetKeyDown(KeyCode.Space) &&
            isGrounded && !isCappy)
        {
            rb.velocity = new Vector2(
                rb.velocity.x,
                gravityFlipped ? -jumpForce : jumpForce
            );

            // SFX lompat
            StopWalkSound();

            if (jumpSound != null)
                jumpSound.PlayTrimmed();

            return;
        }

        // SFX jalan
        HandleWalkSound();
    }

    void HandleWalkSound()
    {
        if (walkSound == null ||
            walkSound.audioSource == null)
            return;

        bool isWalking =
            Mathf.Abs(moveInput) > 0.1f &&
            isGrounded &&
            !isRolling &&
            Mathf.Abs(rb.velocity.y) < 0.1f;

        if (isWalking)
        {
            if (!walkSound.audioSource.isPlaying)
                walkSound.PlayTrimmed();
        }
        else
        {
            StopWalkSound();
        }
    }

    void StopWalkSound()
    {
        if (walkSound != null &&
            walkSound.audioSource != null)
        {
            walkSound.audioSource.Stop();
        }
    }

    void FixedUpdate()
    {
        Vector2 platformVelocity = Vector2.zero;
        bool onMovingPlatform = false;

        if (groundCheck != null)
        {
            Collider2D ground = Physics2D.OverlapCircle(
                groundCheck.position,
                groundCheckRadius,
                groundLayer
            );

            if (ground != null)
            {
                DiagonalMover platform =
                    ground.GetComponentInParent<DiagonalMover>();

                if (platform != null &&
                    rb.velocity.y * Mathf.Sign(rb.gravityScale) <=
                    Mathf.Max(0f, platform.PlatformVelocity.y *
                    Mathf.Sign(rb.gravityScale)) + 0.1f)
                {
                    platformVelocity = platform.PlatformVelocity;
                    onMovingPlatform = true;
                }
            }
        }

        float horizontalSpeed = isRolling
            ? rollDir * rollSpeed
            : moveInput * moveSpeed;

        rb.velocity = new Vector2(
            horizontalSpeed + platformVelocity.x,
            onMovingPlatform ? platformVelocity.y : rb.velocity.y
        );
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(
            groundCheck.position,
            groundCheckRadius
        );
    }
}