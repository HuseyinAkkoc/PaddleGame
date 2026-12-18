using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField] ScoreManager scrManager;
    
    [SerializeField] bool isPlayerGoal;
    private void OnTriggerEnter2D(Collider2D collision)
    {
      
       
       Ball ballScript = collision.GetComponent<Ball>();
      
        if(ballScript !=null)
        {
         

            scrManager.AddScores(isPlayerGoal);
            ballScript.ResetBall();
            Debug.Log("Goal");
           
            
        }
      
        
        
    }
}
