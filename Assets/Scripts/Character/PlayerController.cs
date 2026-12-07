using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float dashCooldown = 1.5f;

    [Header("Visual Jump")]
    [SerializeField] private Transform playerVisual;
    [SerializeField] private float jumpHeight = 0.35f;
    [SerializeField] private float jumpDuration = 0.35f;
    [SerializeField] private float jumpCooldown = 0.6f;

    [Header("Collection")]
    [SerializeField] private float collectionRadius = 0.6f;
    [SerializeField] private float magnetRadius = 0f;

    [Header("Audio")]
    [SerializeField] private AudioSource walkAudioSource;

    private Rigidbody2D rb;
    private CircleCollider2D collectionCollider;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private GameFeedbackManager feedbackManager;

    private Vector2 movement;
    private Vector3 visualStartPosition;

    private bool isDashing = false;
    private bool isJumping = false;

    private float dashCooldownTimer = 0f;
    private float jumpCooldownTimer = 0f;

    public float DashCooldownNormalized =>
        dashCooldown <= 0f ? 0f : Mathf.Clamp01(dashCooldownTimer / dashCooldown);

    public float CollectionRadius => collectionRadius;
    public float MagnetRadius => magnetRadius;

    private void Awake()
    {
        // Gets the main components used by the player.
        rb = GetComponent<Rigidbody2D>();
        collectionCollider = GetComponent<CircleCollider2D>();

        // Sets the starting collection radius.
        if (collectionCollider != null)
            collectionCollider.radius = collectionRadius;

        // Gets the visual components from the assigned player object.
        if (playerVisual != null)
        {
            visualStartPosition = playerVisual.localPosition;
            animator = playerVisual.GetComponent<Animator>();
            spriteRenderer = playerVisual.GetComponent<SpriteRenderer>();
        }
        else
        {
            // Looks for the visual components in the player children.
            animator = GetComponentInChildren<Animator>();
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        // Uses the AudioSource attached to the player if none was assigned.
        if (walkAudioSource == null)
            walkAudioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        // Finds the manager used for visual and audio feedback.
        feedbackManager = FindAnyObjectByType<GameFeedbackManager>();
    }

    private void Update()
    {
        // Stops player actions while the game is paused.
        if (Time.timeScale == 0f)
        {
            StopWalkSound();
            return;
        }

        UpdateCooldowns();

        // Movement input is disabled while the player is dashing.
        if (!isDashing)
            ReadMovement();

        UpdateAnimation();
        UpdateWalkSound();

        // Left Shift activates the dash.
        if (Input.GetKeyDown(KeyCode.LeftShift))
            TryDash();

        // Space activates the visual jump.
        if (Input.GetKeyDown(KeyCode.Space))
            TryJump();
    }

    private void FixedUpdate()
    {
        // The dash coroutine controls velocity while dashing.
        if (isDashing)
            return;

        rb.linearVelocity = movement * moveSpeed;
    }

    private void ReadMovement()
    {
        // Reads horizontal and vertical movement from the keyboard.
        movement = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        ).normalized;

        UpdateFacingDirection();
    }

    private void UpdateAnimation()
    {
        if (animator == null)
            return;

        bool isMoving = movement.sqrMagnitude > 0.01f;

        // Sends movement values to the Animator Blend Trees.
        animator.SetBool("IsMoving", isMoving);
        animator.SetFloat("Horizontal", Mathf.Abs(movement.x));
        animator.SetFloat("Vertical", movement.y);
    }

    private void UpdateFacingDirection()
    {
        if (spriteRenderer == null)
            return;

        // Flips the sprite when the player moves left or right.
        if (movement.x > 0.01f)
            spriteRenderer.flipX = false;
        else if (movement.x < -0.01f)
            spriteRenderer.flipX = true;
    }

    private void UpdateWalkSound()
    {
        if (walkAudioSource == null)
            return;

        // Walking sound only plays during normal movement.
        bool shouldPlay =
            movement.sqrMagnitude > 0.01f &&
            !isDashing &&
            !isJumping;

        if (shouldPlay)
        {
            if (!walkAudioSource.isPlaying)
                walkAudioSource.Play();
        }
        else
        {
            StopWalkSound();
        }
    }

    private void StopWalkSound()
    {
        // Stops the walking audio when the player is not moving.
        if (walkAudioSource != null && walkAudioSource.isPlaying)
            walkAudioSource.Stop();
    }

    private void UpdateCooldowns()
    {
        // Reduces the dash and jump cooldown timers.
        if (dashCooldownTimer > 0f)
            dashCooldownTimer -= Time.deltaTime;

        if (jumpCooldownTimer > 0f)
            jumpCooldownTimer -= Time.deltaTime;
    }

    private void TryDash()
    {
        // Prevents another dash until the cooldown is finished.
        if (isDashing || dashCooldownTimer > 0f)
            return;

        // The player must be moving to perform a dash.
        if (movement.sqrMagnitude <= 0.01f)
            return;

        StartCoroutine(DashCoroutine());
    }

    private IEnumerator DashCoroutine()
    {
        isDashing = true;
        dashCooldownTimer = dashCooldown;

        StopWalkSound();

        // Plays the dash animation.
        if (animator != null)
            animator.SetTrigger("Dash");

        // Plays the dash feedback effect.
        feedbackManager?.PlayDashFeedback(transform.position);

        // Moves the player quickly in the current direction.
        Vector2 dashDirection = movement.normalized;
        rb.linearVelocity = dashDirection * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        // Stops the dash movement.
        rb.linearVelocity = Vector2.zero;
        isDashing = false;
    }

    private void TryJump()
    {
        // Prevents jumping again before the cooldown ends.
        if (isJumping || jumpCooldownTimer > 0f)
            return;

        if (playerVisual == null)
            return;

        StartCoroutine(JumpCoroutine());
    }

    private IEnumerator JumpCoroutine()
    {
        isJumping = true;
        jumpCooldownTimer = jumpCooldown;

        StopWalkSound();

        // Plays the jump animation.
        if (animator != null)
            animator.SetTrigger("Jump");

        // Plays the jump feedback effect.
        if (feedbackManager != null)
            feedbackManager.PlayJumpFeedback();

        float elapsedTime = 0f;

        // Moves only the visual object to simulate a jump.
        while (elapsedTime < jumpDuration)
        {
            elapsedTime += Time.deltaTime;

            float normalizedTime =
                Mathf.Clamp01(elapsedTime / jumpDuration);

            float verticalOffset =
                Mathf.Sin(normalizedTime * Mathf.PI) * jumpHeight;

            playerVisual.localPosition =
                visualStartPosition + Vector3.up * verticalOffset;

            yield return null;
        }

        // Returns the sprite to its original position.
        playerVisual.localPosition = visualStartPosition;
        isJumping = false;
    }

    public void IncreaseCollectionRadius(float amount)
    {
        // Increases the area used to collect nearby objects.
        collectionRadius += amount;

        if (collectionCollider != null)
            collectionCollider.radius = collectionRadius;
    }

    public void IncreaseMagnetRadius(float amount)
    {
        // Increases the distance used by the magnet upgrade.
        magnetRadius += amount;
    }
}