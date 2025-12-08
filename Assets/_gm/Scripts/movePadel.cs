using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class movePadel : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    float moveSpeed = 300.0f;
    Rigidbody2D rb;
    float move;
    float xPos;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        xPos = rb.position.x;


    }

    // Update is called once per frame
    void Update()
    {
        move = Input.GetAxisRaw("Vertical");

    }

    void FixedUpdate()
    {
        Vector2 target = rb.position + Vector2.up * move * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(target);
    }

        void OnEnable()
    {
        Ball.onGoal += UpdateScore;

    }

    void OnDisable()
    {
        Ball.onGoal -= UpdateScore;

    }

    void UpdateScore(Triggers scoredTeam)
    {

        if (scoredTeam == Triggers.AI || scoredTeam == Triggers.Red)
        {
            rb.position = new Vector2(xPos, 0);
        }
    }
}
