using UnityEngine;
using UnityEngine.Video;

public class LogScript : MonoBehaviour
{
    public float speed = 5f;
    public float direction = -1;
    public float leftBound = -8;
    public float rightBound = 8;

    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = Vector2.right * speed * direction;

        if ( direction == -1 && rb.position.x < leftBound)
        {
            rb.position = new Vector2(rightBound, rb.position.y);
        }
        else if ( direction == 1 && rb.position.x > rightBound)
        {
            rb.position = new Vector2(leftBound, rb.position.y);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
         if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
         if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}
