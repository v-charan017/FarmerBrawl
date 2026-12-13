using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 5.5f;
    [SerializeField] private Key jumpKey = Key.Space;

    [Header("Controls")]
    [SerializeField] private Key moveLeftKey = Key.A;
    [SerializeField] private Key moveRightKey = Key.D;

    [Header("Facing Settings")]
    [SerializeField] private Transform opponent;
    [SerializeField] private Transform facingIndicator;

    private Rigidbody rb;
    private float horizontalInput;

    private void FaceOpponent()
    {
        if (opponent == null || facingIndicator == null)
            return;

        Vector3 localPosition = facingIndicator.localPosition;

        if (opponent.position.x > transform.position.x)
            localPosition.x = 0.45f;
        else
            localPosition.x = -0.45f;

        facingIndicator.localPosition = localPosition;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        ReadInput();
        HandleJump();
        FaceOpponent();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void ReadInput()
    {
        if (Keyboard.current == null)
            return;

        horizontalInput = 0f;

        if (Keyboard.current[moveLeftKey].isPressed)
            horizontalInput = -1f;

        if (Keyboard.current[moveRightKey].isPressed)
            horizontalInput = 1f;
    }

    private void Move()
    {
        Vector3 velocity = rb.linearVelocity;

        velocity.x = horizontalInput * moveSpeed;
        velocity.z = 0f;

        rb.linearVelocity = velocity;
    }

    private void HandleJump()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current[jumpKey].wasPressedThisFrame
            && IsGrounded())
        {
            rb.AddForce(
                Vector3.up * jumpForce,
                ForceMode.Impulse
            );
        }
    }

    private bool IsGrounded()
    {
        Vector3 origin = transform.position + Vector3.up * 0.05f;

        return Physics.Raycast(origin, Vector3.down, 1.1f);
    }
}
