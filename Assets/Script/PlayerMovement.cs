using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Input Action")]
    [SerializeField] PlayerInput playerInput;
    [SerializeField] InputActionReference moveActionRef;
    [SerializeField] InputActionReference jumpActionRef;
    private InputAction moveAction;
    private InputAction jumpAction;

    [Header("movement")]
    public float speed;
    private Rigidbody2D rb;
    private Vector2 arahGerak;

    [Header("jump")]
    [SerializeField]private Transform groundCheckPosition;
    [SerializeField]private float groundCheckRadius = 0.5f;
    [SerializeField]private LayerMask groundLayer;
    [SerializeField]private float jumpbuffertimer = 0.12f;
    [SerializeField]private float coyotetimer = 0.25f;
    [SerializeField]private float jumpForce = 10f;
    private float jumpBuffer;
    private float coyoteTime;

    void Awake()
    {
        moveAction = playerInput.actions.FindAction(moveActionRef.action.id);
        jumpAction = playerInput.actions.FindAction(jumpActionRef.action.id);
        rb = GetComponent<Rigidbody2D>();
    }

    void OnMove(InputValue value)
    {
        arahGerak = value.Get<Vector2>();
    }

    void OnJump(InputValue value)
    {
        if(!value.isPressed)return;
        jumpBuffer = jumpbuffertimer;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(jumpBuffer > 0f) jumpBuffer -= Time.deltaTime;
        if(coyoteTime > 0f) coyoteTime -= Time.deltaTime;

        bool onGround = OnGround();
        if (onGround) coyoteTime = coyotetimer;

        checkJump(onGround);
        Move();
    }

    private bool OnGround()
    {
        return Physics2D.OverlapCircle(groundCheckPosition.position, groundCheckRadius, groundLayer) != null;
    }

    private void checkJump(bool onGround)
    {
        if(jumpBuffer <= 0) return;
        if(!onGround && coyoteTime <= 0)return;

        jumpBuffer = 0f;
        coyoteTime = 0f;
        rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
    }

    void Move()
    {
        float x = arahGerak.x * speed;
        rb.linearVelocity = new Vector2(x, rb.linearVelocityY);
    }
}
