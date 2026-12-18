using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Mathematics;

public class PlayerPaddleMovement : MonoBehaviour
{
    InputAction moveAction;
    [SerializeField] float speed = 8f;
    [SerializeField] float yWallLimit=3.9f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         moveAction = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    void Update()
    {
        float input =moveAction.ReadValue<Vector2>().y;
        float yPosition =  transform.position.y + input * speed * Time.deltaTime;
        float yPos = Mathf.Clamp(yPosition, -yWallLimit, yWallLimit);
        transform.position = new Vector3(transform.position.x, yPos, transform.position.z);
        
        

    }
}
