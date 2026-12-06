using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Rigidbody2D body;
    public PlayerInput input;
    public Vector2 moveInput;

    public float speed;


    void Update()
    {
        
    }

    void FixedUpdate()
    {
        handleMove();
    }

    private void handleMove()
    {
        body.linearVelocity = new Vector2((moveInput.x * speed), body.linearVelocity.y );
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
}
