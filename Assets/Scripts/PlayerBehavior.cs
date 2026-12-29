using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBehavior : MonoBehaviour
{
    public int health = 10;
    public int playerDamageDealt = 1;
    public BoxCollider2D playerCollider;
    
    // [SerializeField] private bool

    public float speed = 3f;
    public float jumpHeight = 5f;
    [SerializeField] private int jumpsLeft = 3;
    public bool noJumpsLeft;

    private Rigidbody2D rb2d;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        jumpsLeft = 3;
        //noJumpsLeft = false;
        Debug.Log("InAir false");
    }
    /* private void OnCollisionExit2D(Collision2D collision)
    {
        jumpsLeft--;
        noJumpsLeft = true;
        Debug.Log("InAir True");
    } */

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            jumpsLeft--;
            Debug.Log("Player jumped!");

            if (noJumpsLeft == false)
            {
                rb2d.AddForce(new Vector2(0, jumpHeight), ForceMode2D.Impulse);
            }
        }

        if(jumpsLeft <= 0)
        {
            noJumpsLeft = true;
            jumpsLeft = 0;
            Debug.Log("noJumpsLeft!");
        }
        else
        {
            noJumpsLeft = false;
        }

        Vector2 noMovement = new Vector2(0f, 0f);

        float moveHorizontal = Input.GetAxis("Horizontal");
        if (moveHorizontal > 0)
        {
            {
                rb2d.velocity = new Vector2(speed, rb2d.velocity.y);
            }
        }
        if (moveHorizontal < 0)
        {
            rb2d.velocity = new Vector2(-speed, rb2d.velocity.y);
        }
    }
}
