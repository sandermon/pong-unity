
using UnityEditor.Experimental.GraphView;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class BallControl : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Vector2 direction;
    float speed = 300.0f;
    public Rigidbody2D aiPadel;

    public Rigidbody2D redPadel;

    public bool isStart = false; 


    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

    }

    void Update()
    {
        if (!isStart && Input.GetKeyDown(KeyCode.Space))
        {
            StartBall();
            isStart = true;
        }
    }


    // Update is called once per frame

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("redPadel") || collision.collider.CompareTag("AIPadel"))
        {
            speed = speed + 50;
            rb.linearVelocity = rb.linearVelocity.normalized * speed;
        }

    }
    public void ResetBall()
    {
        rb.position = Vector2.zero;
        rb.linearVelocity = new Vector2(0, 0);
        isStart = false;

    }

    public void StartBall()
    {
        float angel = Random.Range(30f, 60f) * Mathf.Rad2Deg;
        direction = new Vector2(Mathf.Sin(angel), Mathf.Cos(angel)).normalized;
        rb.linearVelocity = direction * speed;
        Debug.Log(direction);

    }
}
