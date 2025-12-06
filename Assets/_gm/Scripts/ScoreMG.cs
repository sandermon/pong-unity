using TMPro;
using UnityEngine;


public class ScoreMG : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Rigidbody2D ball;
    public Rigidbody2D redPadel;
    public Rigidbody2D AIPadel;
    public TMP_Text redScoreOnesText;
    public TMP_Text redScoreTensText;
    public TMP_Text AIScoreOnesText;
    public TMP_Text AIScoreTensText;
    private int redScore;
    private int aiScore;
    float redPadelXPos;
    float AIPadelXPos;

    public BallControl ballControl;
    public movePadel movePadel;
    public AIPaddle aIPaddle;
    void Start()
    {
        redPadelXPos = redPadel.position.x;
        AIPadelXPos = AIPadel.position.x;

    }

    // Update is called once per frame
    void Update()
    {
        float ballXPos = ball.position.x;

        if (ballXPos > AIPadelXPos || ballXPos < redPadelXPos)
        {
            ballControl.isStart = false;
            ballControl.ResetBall();
            movePadel.ResetRedPadel();
            aIPaddle.ResetAIPadel();

            if (ballXPos > AIPadelXPos)
            {
                redScore++;
                if (redScore < 10)
                {
                    redScoreOnesText.text = redScore.ToString();
                }
                else
                {
                    redScoreOnesText.text = (redScore - 10).ToString();
                    redScoreTensText.text = 1.ToString();
                    
                }

            }

            if (ballXPos < redPadelXPos)
            {
                aiScore++;
                if (aiScore < 10)
                {
                    AIScoreOnesText.text = aiScore.ToString();
                }
                else
                {
                    AIScoreOnesText.text = (aiScore - 10).ToString();
                    AIScoreTensText.text = 1.ToString();
                    
                }
                
            }

        }
        
    }
}
