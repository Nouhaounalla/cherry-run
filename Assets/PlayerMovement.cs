using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] int speed = 7;
    [SerializeField] int jumpForce = 14;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        
        float dirx = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(dirx * 7f, rb.velocity.y);

        if (Input.GetButtonDown("Jump"))
        {
            rb.velocity = new Vector2(rb.velocity.x, 7f);
        }

        if (dirx > 0f)
        {
            anim.SetBool("running", true);
            sprite.flipX = false;
        }
        else if (dirx < 0f)
        {
            anim.SetBool("running", true);
            sprite.flipX = true;
        }
        else
        {
            anim.SetBool("running", false);
        }
    }
}