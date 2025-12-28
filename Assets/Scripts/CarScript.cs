using UnityEngine;

public class CarScript : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;

    public float direction = -1;

    public float leftBound = -9;
    public float rightBound = 9;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    void FixedUpdate()
    {
        rb.linearVelocity = Vector2.right * speed * direction;

        if (direction == -1 && rb.position.x < leftBound)
        {
            rb.position = new Vector2(rightBound, rb.position.y);
        } 
        else if (direction == 1 && rb.position.x > rightBound)
        {
            rb.position = new Vector2(leftBound, rb.position.y);
        }
    }
}
