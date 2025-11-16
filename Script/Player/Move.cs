using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move : MonoBehaviour
{
    [Header("速度控制")]
    public float moveSpeed = 10f;
    public float currentSpeed;
    public float faceDir;
    public bool facingRight = true;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentSpeed = moveSpeed;
        faceDir = rb.transform.localScale.x;
    }

    void Update()
    {
        Moves();
        CanFlip();
    }

    void Moves()
    {                               //Input.GetAxisRaw("Horizontal")--监听键盘输入A和D，值总是0，1，-1
        rb.velocity = new Vector2(Input.GetAxisRaw("Horizontal") * currentSpeed, rb.velocity.y);
    }

    void CanFlip()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");

        if (horizontal > 0 && !facingRight)
        {
            Flip();
        }
        else if (horizontal < 0 && facingRight)
        {
            Flip();
        }
    }
    void Flip()     //翻转
    {
        facingRight = !facingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}
