
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : NetworkBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;

    [SerializeField]
    [Range(0.1f, 1f)]
    private float backwardSpeedMultiplier = 0.7f;

    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 5.5f;
    [SerializeField] private Key jumpKey = Key.Space;

    [Header("Controls")]
    [SerializeField] private Key moveLeftKey = Key.A;
    [SerializeField] private Key moveRightKey = Key.D;

    [Header("Facing Settings")]
    [SerializeField] private Transform opponent;

    [Header("Animation")]
    [SerializeField] private float movementThreshold = 0.05f;

    private Rigidbody rb;
    private Animator characterAnimator;
    private HealthSystem healthSystem;

    private float horizontalInput;
    private float serverHorizontalInput;

    private bool jumpRequested;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        characterAnimator = GetComponentInChildren<Animator>();
        healthSystem = GetComponent<HealthSystem>();

        Transform visualRoot = transform.Find("VisualRoot");

        FacingController facingController =
            GetComponent<FacingController>();

        if (facingController != null && visualRoot != null)
        {
            facingController.visualRoot = visualRoot;
        }
    }

    public override void OnNetworkSpawn()
    {
        Debug.Log(
            "Player spawned. Owner: " + OwnerClientId +
            " | IsOwner: " + IsOwner +
            " | IsServer: " + IsServer
        );

        FindOpponent();
    }

    private void Update()
    {
        if (opponent == null)
            FindOpponent();

        if (IsSpawned && !IsDead())
            UpdateAnimation();

        if (!IsSpawned || !IsOwner || !IsClient || IsDead())
            return;

        ReadInput();

        if (Keyboard.current != null &&
            Keyboard.current[jumpKey].wasPressedThisFrame)
        {
            RequestJumpRpc();
        }
    }

    private void FixedUpdate()
    {
        if (!IsSpawned || !IsServer)
            return;

        // A dead player cannot move or jump.
        if (IsDead())
        {
            serverHorizontalInput = 0f;
            horizontalInput = 0f;
            jumpRequested = false;

            Vector3 stoppedVelocity = rb.linearVelocity;

            stoppedVelocity.x = 0f;
            stoppedVelocity.z = 0f;

            rb.linearVelocity = stoppedVelocity;

            return;
        }

        Move();

        if (jumpRequested)
        {
            if (IsGrounded())
            {
                rb.AddForce(
                    Vector3.up * jumpForce,
                    ForceMode.Impulse
                );
            }

            jumpRequested = false;
        }
    }

    private bool IsDead()
    {
        return healthSystem != null && healthSystem.IsDead;
    }

    private void UpdateAnimation()
    {
        if (characterAnimator == null || IsDead())
            return;

        bool grounded = IsGrounded();

        bool moving =
            grounded &&
            Mathf.Abs(rb.linearVelocity.x) > movementThreshold;

        float facingDirection = GetFacingDirection();

        bool movingBackward =
            moving &&
            rb.linearVelocity.x * facingDirection < -movementThreshold;

        bool movingForward = moving && !movingBackward;

        bool jumping = !grounded;

        characterAnimator.SetBool("IsMoving", movingForward);
        characterAnimator.SetBool("IsMovingBackward", movingBackward);
        characterAnimator.SetBool("IsGrounded", grounded);
        characterAnimator.SetBool("IsJumping", jumping);
    }

    private void FindOpponent()
    {
        PlayerMovement[] players =
            FindObjectsByType<PlayerMovement>(
                FindObjectsSortMode.None
            );

        foreach (PlayerMovement player in players)
        {
            if (player == this || !player.IsSpawned)
                continue;

            if (player.OwnerClientId == OwnerClientId)
                continue;

            opponent = player.transform;

            FacingController facingController =
                GetComponent<FacingController>();

            if (facingController != null)
                facingController.opponent = opponent;

            Debug.Log(
                "Opponent assigned for player " +
                OwnerClientId + ": " + player.OwnerClientId
            );

            break;
        }
    }

    private float GetFacingDirection()
    {
        if (opponent != null &&
            opponent.position.x < transform.position.x)
        {
            return -1f;
        }

        return 1f;
    }

    private void ReadInput()
    {
        if (Keyboard.current == null || IsDead())
            return;

        horizontalInput = 0f;

        if (Keyboard.current[moveLeftKey].isPressed)
            horizontalInput = -1f;

        if (Keyboard.current[moveRightKey].isPressed)
            horizontalInput = 1f;

        SubmitMovementInputRpc(horizontalInput);
    }

    [Rpc(
        SendTo.Server,
        InvokePermission = RpcInvokePermission.Owner,
        Delivery = RpcDelivery.Unreliable
    )]
    private void SubmitMovementInputRpc(float input)
    {
        if (IsDead())
        {
            serverHorizontalInput = 0f;
            return;
        }

        serverHorizontalInput = Mathf.Clamp(input, -1f, 1f);
    }

    [Rpc(
        SendTo.Server,
        InvokePermission = RpcInvokePermission.Owner
    )]
    private void RequestJumpRpc()
    {
        if (IsDead())
            return;

        jumpRequested = true;
    }

    private void Move()
    {
        Vector3 velocity = rb.linearVelocity;

        float facingDirection = GetFacingDirection();

        bool movingForward =
            serverHorizontalInput * facingDirection > 0f;

        float currentSpeed = movingForward
            ? moveSpeed
            : moveSpeed * backwardSpeedMultiplier;

        velocity.x = serverHorizontalInput * currentSpeed;
        velocity.z = 0f;

        rb.linearVelocity = velocity;
    }

    private bool IsGrounded()
    {
        Vector3 origin =
            transform.position + Vector3.up * 0.05f;

        return Physics.Raycast(
            origin,
            Vector3.down,
            1.1f
        );
    }
}
