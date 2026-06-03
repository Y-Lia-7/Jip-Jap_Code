using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    private float input;

    private Rigidbody2D rb;
    private bool isGrounded;

    public Vector2 movement;

    public Vector2 screenBounds;

    public float playerHalfWidth;

    //public float XPosLastFrame;
    private void Start()
    {
        screenBounds = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));
        playerHalfWidth = spriteRenderer.bounds.extents.x;

        rb = GetComponent<Rigidbody2D>();
    }

    private void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            animator.SetTrigger("jump");
        }
    }

    private void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        animator.SetBool("isGrounded", isGrounded);
    }


    //private void FlipCharacterX()
    //{

    //    if (Math.Round(transform.position.x, 2)  > Math.Round(XPosLastFrame, 2))
    //    {
    //        print("flip right");
    //        spriteRenderer.flipX = true;//false
    //        XPosLastFrame = transform.position.x;
    //        animator.SetBool("isRunning", true);
    //    }
    //    else if (Math.Round(transform.position.x, 2) < Math.Round(XPosLastFrame, 2))
    //    {
    //        print("Flip left");
    //        spriteRenderer.flipX = false;//true
    //        XPosLastFrame = transform.position.x;
    //        animator.SetBool("isRunning", true);
    //    } else 
    //    {
    //        print("Static");
    //        spriteRenderer.flipX = spriteRenderer.flipX;
    //        XPosLastFrame = transform.position.x;
    //        animator.SetBool("isRunning", false);
    //    }
    //    print(XPosLastFrame);

    //}
    private void HandleAnimationAndFlip(float input)
    {
        // Running animation
        animator.SetBool("isRunning", Mathf.Abs(input) > 0.01f);

        // Flip sprite
        if (input > 0)
            spriteRenderer.flipX = true; //false
        else if (input < 0)
            spriteRenderer.flipX = false; //true
    }
    private void HandleMovement()
    {
        float input = Input.GetAxis("Horizontal");

        rb.linearVelocity = new Vector2(input * speed, rb.linearVelocity.y);

        HandleAnimationAndFlip(input);
    }
    //private void HandleMovement()
    //{
    //    float input = Input.GetAxis("Horizontal");

    //    rb.linearVelocity = new Vector2(input * speed, rb.linearVelocity.y);
    //}

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            collision.gameObject.SetActive(false);
        }
    }

    private void FixedUpdate()
    {
        HandleMovement();
        //FlipCharacterX();
        rb.linearVelocity = new Vector2(input * speed, rb.linearVelocity.y);

    }

private void Update()
    {
        input = Input.GetAxis("Horizontal");
        HandleMovement();
        CheckGround();
        HandleJump();
        //FlipCharacterX();
    }
}
