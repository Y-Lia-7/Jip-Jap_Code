using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TwoPlayerMovement : MonoBehaviour
{
    [Header("Player 1 Settings (WASD)")]
    public SpriteRenderer spriteRenderer1;
    public Rigidbody2D rb1;
    public float moveSpeed1 = 5f;
    public float jumpForce1 = 7f;
    public Transform groundCheck1;
    public LayerMask groundLayer1;

    [Header("Player 2 Settings (Arrow Keys)")]
    public SpriteRenderer spriteRenderer2;
    public Rigidbody2D rb2;
    public float moveSpeed2 = 5f;
    public float jumpForce2 = 7f;
    public Transform groundCheck2;
    public LayerMask groundLayer2;

    private float groundCheckRadius = 0.2f;

    void Update()
    {
        HandlePlayer1();
        HandlePlayer2();
    }

    void HandlePlayer1()
    {
        // Horizontal movement (A = -1, D = +1)
        float move = 0f;

        if (Input.GetKey(KeyCode.A))
        {
            move = -1f;
            spriteRenderer1.flipX = true;
        }
        if (Input.GetKey(KeyCode.D))
        {
            move = 1f;
            spriteRenderer1.flipX = false;
        }

        rb1.linearVelocity = new Vector2(move * moveSpeed1, rb1.linearVelocity.y);

        // Jump (W)
        bool isGrounded = Physics2D.OverlapCircle(groundCheck1.position, groundCheckRadius, groundLayer1);
        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            rb1.linearVelocity = new Vector2(rb1.linearVelocity.x, jumpForce1);
        }

    }

    void HandlePlayer2()
    {
        float move1 = 0f;

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            move1 = -1f;
            spriteRenderer2.flipX = false;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            move1 = 1f;
            spriteRenderer2.flipX = true;
        }

        rb2.linearVelocity = new Vector2(move1 * moveSpeed2, rb2.linearVelocity.y);

        // Jump (UpArrow)
        bool isGrounded1 = Physics2D.OverlapCircle(groundCheck2.position, groundCheckRadius, groundLayer2);
        if (Input.GetKeyDown(KeyCode.UpArrow) && isGrounded1)
        {
            rb2.linearVelocity = new Vector2(rb2.linearVelocity.x, jumpForce2);
        }
    }
}