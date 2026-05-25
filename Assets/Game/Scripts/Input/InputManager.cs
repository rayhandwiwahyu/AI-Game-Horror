using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour, GameInputAction.IPlayerActions
{
    // =========================
    // INPUT SYSTEM
    // =========================

    private GameInputAction _inputAction;

    // =========================
    // MOVEMENT VARIABLES
    // =========================

    // Input direction
    private Vector3 _movementDirection;

    // Velocity horizontal
    private Vector3 _velocityXZ;

    // Velocity vertical
    private float _velocityY;

    // Grounded status
    private bool _isGrounded;

    // Sprint status
    private bool _isSprint;

    // =========================
    // MOVEMENT SETTINGS
    // =========================

    // Walk speed
    [SerializeField]
    private float _walkSpeed = 3f;

    // Sprint speed
    [SerializeField]
    private float _sprintSpeed = 6f;

    // Current speed
    private float _currentSpeed;

    // Acceleration
    [SerializeField]
    private float _acceleration = 10f;

    // Gravity scale
    [SerializeField]
    private float _gravityScale = 1f;

    // Character Controller
    [SerializeField]
    private CharacterController _characterController;

    // =========================
    // UNITY FUNCTIONS
    // =========================

    private void Awake()
    {
        // Setup input
        _inputAction = new GameInputAction();

        _inputAction.Enable();
        _inputAction.Player.Enable();

        _inputAction.Player.SetCallbacks(this);

        // Default speed
        _currentSpeed = _walkSpeed;
    }

    private void Update()
    {
        // Check ground
        CheckIsGrounded();

        // Reset gravity
        ResetVelocityY();

        // Calculate acceleration
        CalculateAcceleration();

        // Move player
        Move();
    }

    private void OnDisable()
    {
        _inputAction.Player.Disable();
    }

    // =========================
    // INPUT CALLBACKS
    // =========================

    public void OnMove(InputAction.CallbackContext context)
    {
        Vector2 inputDirection = context.ReadValue<Vector2>();

        _movementDirection = new Vector3(
            inputDirection.x,
            0,
            inputDirection.y
        );
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Interact");
        }
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        // Saat tombol sprint ditekan
        if (context.performed)
        {
            _isSprint = true;
        }

        // Saat tombol sprint dilepas
        if (context.canceled)
        {
            _isSprint = false;
        }
    }

    // =========================
    // GROUND CHECK
    // =========================

    private void CheckIsGrounded()
    {
        LayerMask groundLayer = LayerMask.GetMask("Ground");

        _isGrounded = Physics.CheckSphere(
            transform.position + Vector3.down * 1f,
            0.5f,
            groundLayer
        );
    }

    // =========================
    // RESET GRAVITY
    // =========================

    private void ResetVelocityY()
    {
        if (_isGrounded == true && _velocityY < 0)
        {
            _velocityY = -2f;
        }
    }

    // =========================
    // ACCELERATION
    // =========================

    private void CalculateAcceleration()
    {
        // Jika player bergerak
        if (_movementDirection.magnitude > 0.01f)
        {
            // Sprint
            if (_isSprint)
            {
                _currentSpeed +=
                    _acceleration * Time.deltaTime;

                // Batasi max speed sprint
                _currentSpeed = Mathf.Clamp(
                    _currentSpeed,
                    _walkSpeed,
                    _sprintSpeed
                );
            }
            else
            {
                // Kembali ke walk speed
                _currentSpeed -=
                    _acceleration * Time.deltaTime;

                _currentSpeed = Mathf.Clamp(
                    _currentSpeed,
                    _walkSpeed,
                    _sprintSpeed
                );
            }
        }
        else
        {
            // Jika diam
            _currentSpeed = 0;
        }
    }

    // =========================
    // CALCULATE XZ VELOCITY
    // =========================

    private void CalculateVelocityXZ()
    {
        // Camera direction
        Transform cameraTransform = Camera.main.transform;

        // Camera right
        Vector3 xDirection =
            _movementDirection.x *
            cameraTransform.right;

        // Camera forward
        Vector3 zDirection =
            _movementDirection.z *
            cameraTransform.forward;

        // Combine direction
        Vector3 direction =
            xDirection + zDirection;

        // Hilangkan Y
        direction.y = 0;

        // Jika bergerak
        if (_movementDirection.magnitude > 0.01f)
        {
            _velocityXZ =
                direction.normalized *
                _currentSpeed *
                Time.deltaTime;
        }
        else
        {
            _velocityXZ = Vector3.zero;
        }
    }

    // =========================
    // CALCULATE GRAVITY
    // =========================

    private void CalculateVelocityY()
    {
        _velocityY +=
            Physics.gravity.y *
            _gravityScale *
            Time.deltaTime;
    }

    // =========================
    // MOVE PLAYER
    // =========================

    private void Move()
    {
        // Hitung movement horizontal
        CalculateVelocityXZ();

        // Hitung gravity
        CalculateVelocityY();

        // Gabungkan velocity
        Vector3 velocity = new Vector3(
            _velocityXZ.x,
            _velocityY,
            _velocityXZ.z
        );

        // Gerakkan character
        _characterController.Move(velocity);
    }
}