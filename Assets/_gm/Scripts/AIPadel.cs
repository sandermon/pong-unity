using UnityEngine;

public class AIPaddle : MonoBehaviour
{
    public Rigidbody2D rb;
    public Rigidbody2D ball;

    public float moveSpeed = 4f;
    private float xPos;

    private bool isCollision = true;

    private Vector2 targetPosition;

    void Start()
    {
        xPos = rb.position.x;
    }

    void FixedUpdate()
    {
        // فقط وقتی توپ وارد نصفه زمین AI شد
        if (ball.position.x > 0)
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

        // حرکت فیزیکی درست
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
        public void ResetAIPadel()
    {
        rb.position =new Vector2(xPos, 0);
    }
}
