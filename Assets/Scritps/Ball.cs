using UnityEngine;


public class Ball : MonoBehaviour
{
    [SerializeField] AudioManager audioManager;
    [SerializeField] float ballSpeed =7f;
    [SerializeField] float maxBallSpeed = 25f;
    [SerializeField] float extraSpeed = 0.5f;
    [SerializeField] float currentBallSpeed;
    Rigidbody2D myRigidBody ;
    void Start()
    {
        myRigidBody = GetComponent<Rigidbody2D>();
        currentBallSpeed = ballSpeed;
        LaunchBall();
        

       
    }

    public void LaunchBall()
    {
        float directionY = Random.Range(-1f, 1f);
        int directionX = Random.Range(0, 2) == 0 ? -1 : 1;
        myRigidBody.linearVelocity = new Vector2(directionX, directionY).normalized * currentBallSpeed;
    }

    public void ResetBall()
    {
        transform.position = new Vector3(0f, 0f, 0f);
        currentBallSpeed = ballSpeed;
        LaunchBall();
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag== "Paddle")
        {
            currentBallSpeed += extraSpeed;
            audioManager.PlayRacketHit();

            currentBallSpeed = Mathf.Min(currentBallSpeed, maxBallSpeed);
            myRigidBody.linearVelocity = myRigidBody.linearVelocity.normalized * currentBallSpeed;
        }
    }
}
