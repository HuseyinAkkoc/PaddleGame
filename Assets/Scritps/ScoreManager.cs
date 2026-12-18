using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class ScoreManager : MonoBehaviour
{

    int aiScore;
    int playerScore;

    [SerializeField] TMP_Text playerScoreText;
    [SerializeField] TMP_Text aiScoreText;
    [SerializeField] TMP_Text winnerText;

    [SerializeField] GameObject winnerPanel;

    [SerializeField] int winScore = 3;

    [SerializeField] AudioManager audioManager;

    void Start()
    {
        winnerPanel.gameObject.SetActive(false);
    }
    public void AddScores(bool value)
    {
        if (value)
        {
            aiScore++;
            aiScoreText.text = aiScore.ToString();
            
            Debug.Log("aiScore score + 1");
            
        }
        else 
        {
            playerScore++;
            playerScoreText.text = playerScore.ToString();
            Debug.Log("player score + 1");
           
           
        }
        audioManager.PlayGoalSound();
        Debug.Log($"Player score : {playerScore}, Ai score : {aiScore}");
        CheckWinner();
    }

   void CheckWinner()
    {
        if (playerScore >= winScore)
        {
            Debug.Log("Winner Player");
           
            winnerText.text = "Player Win!";
        }
        else if (aiScore >= winScore)
        {
            Debug.Log("Winner AI");
          
            winnerText.text = "Ai Win!";
        }
        else { return; }
        audioManager.PlayVictorySound();
        Time.timeScale = 0f;
        winnerPanel.gameObject.SetActive(true);
    }



    public void PlayAgain()
    {

        winnerPanel.gameObject.SetActive(false);
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("GAME");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("START");
    }
}


