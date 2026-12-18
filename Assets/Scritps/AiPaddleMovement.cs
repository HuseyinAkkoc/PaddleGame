using Unity.VisualScripting;
using UnityEngine;

public class AiPaddleMovement : MonoBehaviour
{
    [SerializeField] Transform ballTransform;
    [SerializeField] float aiPaddleSpeed = 3f;
    [SerializeField] float wallLimit =3.9f;
   

    
    void Update()
    {
        float current = transform.position.y;
        float target = ballTransform.position.y;
        float result = Mathf.MoveTowards(current, target, aiPaddleSpeed * Time.deltaTime);

        float yPos = Mathf.Clamp(result, -wallLimit, wallLimit);
        transform.position = new Vector3(transform.position.x, yPos , transform.position.z) ;
    }
}
