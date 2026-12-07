using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Rigidbody2D body;
    public PlayerInput input;
  

    public float speed;
    public float jumpStrength;
    public int facingDirection = 1;

    //Grounded check variabls
    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask groundLayer;
    public bool isGrounded;

    //Inputs
    public Vector2 moveInput;
    public bool jumpIsPressed;
    public bool jumpIsReleased;


    void Update()
    {
        FlipSprite();        
    }

    void FixedUpdate()
    {
        HandleMove();
        HandleJump();
        CheckGrounded();
    }

    void FlipSprite()
    {
        if(body.linearVelocity.x > 0.01)
        {
            facingDirection = 1;
        }
        else if(body.linearVelocity.x < -0.01)
        {
            facingDirection = -1;
        }
        transform.localScale = new Vector3(facingDirection, 1, 1);
    }

    void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void HandleMove()
    {
        body.linearVelocity = new Vector2((moveInput.x * speed), body.linearVelocity.y );
    }

    private void HandleJump()
    {
        if(jumpIsPressed == true && isGrounded)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpStrength);
            jumpIsPressed = false;
            jumpIsReleased = false;
        }
        else if(jumpIsReleased && !isGrounded)
        {
            if(body.linearVelocity.y > 0){
                body.linearVelocity = new Vector2(body.linearVelocity.x, 0);
            }
            jumpIsReleased = false;
        }
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            jumpIsPressed = true;
            jumpIsReleased = false;
        }
        else
        {
            jumpIsReleased = true;
        }
    }
}
