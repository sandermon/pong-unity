using UnityEngine;

public class Ball : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Vector2 direction;
    float speed = 300.0f;
    private Rigidbody2D rb;

    public bool isStart = false;

    public static event System.Action<Triggers> onGoal;
    public static event System.Action<Triggers, float> onMove;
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
    // It can be optimized?


    // Update is called once per frame

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<movePadel>() || collision.collider.GetComponent<AIPaddle>())
        {
            speed = speed + 50;
            rb.linearVelocity = rb.linearVelocity.normalized * speed;
        }
    }
    // It can be optimazes?


    void OnTriggerEnter2D(Collider2D collision)
    {
        Gates gates = collision.GetComponent<Gates>();
        if (gates == null) return;


        if (gates.gate == Triggers.Red || gates.gate == Triggers.AI)
        {
            onGoal?.Invoke(gates.gate == Triggers.Red ? Triggers.AI : Triggers.Red);
            ResetBall();
        }
        else if (gates.gate == Triggers.Mid)
        {
            onMove?.Invoke(Triggers.Mid, rb.linearVelocityX);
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
