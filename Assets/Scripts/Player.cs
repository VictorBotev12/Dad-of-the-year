using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class Player : MonoBehaviour
{
    public Rigidbody2D body;
    public PlayerInput input;
    public Animator animator;


    public int facingDirection = -1;

    public int money = 100;
    public int crankLevel = 0;

    //Movement variables
    public float speed;
    public float jumpStrength;
    public float normalGravity;
    public float jumpGravity;
    public float fallGravity;
    public float jumpCutStrength;
  

    //Grounded check variabls
    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask groundLayer;
    public bool isGrounded;

    //Inputs
    public Vector2 moveInput;
    public bool jumpIsPressed;
    public bool jumpIsReleased;

    void Start() 
    {
        body.gravityScale = normalGravity;
        InvokeRepeating("LoseMoney", 2f, 1f);
    }

    void Update()
    {
        FlipSprite();        
    }

    void FixedUpdate()
    {
        HandleMove();
        HandleJump();
        CheckGrounded();
        ApplyVariableGravity();
        CheckDeath();
        HandleAnimations();
    }

    void FlipSprite()
    {
        if(body.linearVelocity.x > 0.01)
        {
            facingDirection = -1;
        }
        else if(body.linearVelocity.x < -0.01)
        {
            facingDirection = 1;
        }
        transform.localScale = new Vector3(facingDirection, 1, 1);
    }

    void HandleAnimations()
    {
        animator.SetBool("IsIdle", moveInput.x < 0.1f && moveInput.x > -0.1f && isGrounded);
        animator.SetBool("IsJumping", !isGrounded);
        animator.SetBool("IsWalking", (moveInput.x > 0.1f || moveInput.x < -0.1f) && isGrounded);
    }

    private void CheckDeath()
    {
        if(money <= 0)
        {
            SceneManager.LoadScene("ba");
        }
    }

    public void RecievePaycheck()
    {
        speed += 4;
        money += 1200;
        jumpStrength += 3f;
        crankLevel += 1;
    }

    private void LoseMoney(){
        money -= 75;
    }

    void ApplyVariableGravity()
    {
        if(body.linearVelocity.y < -0.1f)
        {
            body.gravityScale = fallGravity;
        }
        else if(body.linearVelocity.y > 0.1f)
        {
            body.gravityScale = jumpGravity;
        }
        else
        {
            body.gravityScale = normalGravity;
        }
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
            jumpIsReleased = false;
        }
        if(jumpIsReleased)
        {
            if(body.linearVelocity.y > 0){
                body.linearVelocity = new Vector2(body.linearVelocity.x, body.linearVelocity.y * jumpCutStrength);
            }
            jumpIsReleased = false;
        }
        jumpIsPressed = false;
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
