using UnityEngine;

public class AIPaddle : MonoBehaviour
{
    public Rigidbody2D rb;
    public Rigidbody2D ball;

    public float moveSpeed = 4f;
    private float xPos;

    private bool isCollision = true;
    private bool aiActive = false;

    private Vector2 targetPosition;

    void Start()
    {
        xPos = rb.position.x;
    }

    void FixedUpdate()
    {
        if (aiActive)
        {

            if (isCollision)
            {
                float desiredY = ball.position.y;
                targetPosition = new Vector2(xPos, desiredY);
            }
        }
        else
        {
            isCollision = true;
            targetPosition = rb.position;

        }

        rb.MovePosition(
            Vector2.MoveTowards(rb.position, targetPosition, moveSpeed * Time.fixedDeltaTime)
        );
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ball"))
        {
            isCollision = false;
            targetPosition = new Vector2(xPos, 0);
        }
    }

    void OnEnable()
    {
        Ball.onMove += PaddleMover;
    }

    void OnDisable()
    {
        Ball.onMove -= PaddleMover;
    }

    void PaddleMover(Triggers mider, float linerspeed)
    {
        if (mider == Triggers.Mid && linerspeed >= 0.0001)
        {
            aiActive = true;
        }
        else
        {
            rb.position = new Vector2(xPos, 0);
            aiActive = false;
        }

    }
}
