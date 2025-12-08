using TMPro;
using UnityEngine;


public class ScoreMG : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TMP_Text redScoreText;
    public TMP_Text AIScoreText;
    private int redScore = 9;
    private int aiScore = 9;
    

 // subscriber Method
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

        if (scoredTeam == Triggers.Red)
        {
            redScore++;
            redScoreText.text = redScore.ToString();
            
            
        }
        else
        {
            aiScore++;
            AIScoreText.text = aiScore.ToString();
            
        }
        //باید درست بشن اینا هم./
    }


}
