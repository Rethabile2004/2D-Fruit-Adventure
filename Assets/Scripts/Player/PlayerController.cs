using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

// RE Siase Student Number: 222052986
// Game Mechanic: Handles player movement, jumping (double jump), ground check, and animations
// How to play: right and left arrows to move, press space bar for jumping, and for double jump press and hold the space bar
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheckPosition;   // assign GroundCheck child in Inspector
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;           // assign "Ground" layer in Inspector

    public int maxJumps = 2;                // change to 3 for triple jump etc.

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sr;

    private bool isGrounded;
    private float horizontalInput;
    private int jumpsRemaining;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();     // for hit flash effect
    }

    private void Update()
    {
        // check if player is on ground
        isGrounded = Physics2D.OverlapCircle(
            groundCheckPosition.position,
            groundCheckRadius,
            groundLayer
        );

        // read left/right input (A/D or Arrow keys)
        horizontalInput = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            horizontalInput = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            horizontalInput = 1f;

        // reset jumps when on ground
        if (isGrounded)
            jumpsRemaining = maxJumps;

        // jump input
        if (Keyboard.current.spaceKey.wasPressedThisFrame && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsRemaining--;
            if (jumpsRemaining == 0)
                StartCoroutine(DoubleJumpAnim());
        }

        // flip sprite left/right
        if (horizontalInput > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (horizontalInput < 0)
            transform.localScale = new Vector3(-1, 1, 1);

        // update animator
        animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
        animator.SetBool("isGrounded", isGrounded);
    }

    private void FixedUpdate()
    {
        // apply horizontal movement (physics friendly)
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    private IEnumerator DoubleJumpAnim()
    {
        animator.SetBool("DoubleJump", true);     // play double jump animation
        yield return new WaitForSeconds(0.4f);    // match animation length
        animator.SetBool("DoubleJump", false);    // reset
    }

    // called from EnemyDamage when player is hit
    public void FlashHit()
    {
        StartCoroutine(HitFlash());
    }

    private IEnumerator HitFlash()
    {
        // flash red 3 times
        for (int i = 0; i < 3; i++)
        {
            sr.color = new Color(1f, 0.2f, 0.2f, 0.5f);   // red transparent
            yield return new WaitForSeconds(0.15f);
            sr.color = Color.white;                       // back to normal
            yield return new WaitForSeconds(0.15f);
        }
    }
}