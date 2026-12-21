using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
// Player Variables
    private Rigidbody2D rb;
    public InputSystem_Actions actions;

    private SpriteRenderer spriteRenderer;

    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    float moveInput = 0f;


// Groound Check
    public Transform groundCheckTransform;
    public float groundCheck_radius;
    public LayerMask groundLayer;
    private bool isGrounded;

// Flame
    public SpriteRenderer flame_sprite;

    void Awake()
    {
        actions = new InputSystem_Actions();
    }
    void OnEnable()
    {
        actions.Player.Enable();      
        actions.Player.Move.performed += Movement;  
        actions.Player.Jump.performed += Jumping;  

        actions.Player.Move.canceled += Movement;  
        actions.Player.Jump.canceled += Jumping;  

    }
    void OnDisable()
    {
        actions.Player.Disable();      
        actions.Player.Move.performed -= Movement;  
        actions.Player.Jump.performed -= Jumping;  

    }

    void Movement(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>().x;
    }

    void Jumping(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            if (isGrounded)
            {
                rb.linearVelocityY = jumpForce;
            }
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheckTransform.position, groundCheck_radius, groundLayer);
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        if (moveInput < 0)
        {
            spriteRenderer.flipX = true;
            flame_sprite.flipX = true;
        }
        else if (moveInput > 0)
        {
            spriteRenderer.flipX = false;
            flame_sprite.flipX = false;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheckTransform.position, groundCheck_radius);
    }
}
