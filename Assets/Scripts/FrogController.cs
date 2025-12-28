using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class FrogController : MonoBehaviour

{
    public InputAction moveAction;
    public float gridSize = 1f;
    public float moveCooldown = 0.2f;

    public Vector2 minBound = new Vector2(-8f,-4.5f);
    public Vector2 maxBound = new Vector2(8f,0f);

    private bool canMove = true;


    void Awake()
    {
        moveAction = InputSystem.actions.FindAction("move");
    }
    void OnEnable()
    {
        moveAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        gameObject.transform.position = new Vector2(0f,-4.5f);
    }

    // Update is called once per frame
    void Update()
    {

        if (!canMove) return;

        Vector2 input = moveAction.ReadValue<Vector2>();

        if (input == Vector2.zero) return;

        Vector2 direction = GetCardinalDirection(input);
        Vector2 targetPosition = (Vector2)transform.position + direction * gridSize;

        targetPosition.x = Mathf.Clamp(targetPosition.x, minBound.x, maxBound.x);
        targetPosition.y = Mathf.Clamp(targetPosition.y, minBound.y, maxBound.y);

        if ( (Vector2)transform.position != targetPosition){
            transform.position = targetPosition;
            canMove = false;
            Invoke(nameof(ResetMove),moveCooldown);
        }
        
    }


    void ResetMove()
    {
        canMove = true;
    }

    Vector2 GetCardinalDirection(Vector2 input)
    {
        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
        {
            return new Vector2(Mathf.Sign(input.x),0);
        }
        else
        {
            return new Vector2(0,Mathf.Sign(input.y));
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Finish"))
        {
            
            HomeScript Home = collision.GetComponent<HomeScript>();
            if (Home != null)
            {
                ReachedHome(Home);
            }
            
        }

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Respawn"))
        {
            Die();
            return;
        }
    }

    void ReachedHome(HomeScript home)
    {
        if (home.isOccupied)
        {
            Die();
            return;
        }

        home.Occupy();

        transform.position = home.transform.position;
        transform.rotation = Quaternion.Euler(0,0,180);
        canMove = false;


        GameManager.Insatance.ReachedHome(this);
    }

    void Die()
    {
        Destroy(gameObject);
        GameManager.Insatance.SpawnFrog();
    }


}
