using UnityEngine;

public class PlayerCharacterMovement : MonoBehaviour
{
    // =========================
    // MOVEMENT VARIABLES
    // =========================

    // Menyimpan arah movement
    private Vector3 _movementDirection;

    // Velocity horizontal
    private Vector3 _velocityXZ;

    // Velocity vertical (gravity)
    private float _velocityY;

    // Status grounded
    private bool _isGrounded;

    // Status sprint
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

    // =========================
    // COMPONENT REFERENCES
    // =========================

    [SerializeField]
    private CharacterController _characterController;

    // =========================
    // PROPERTIES
    // =========================

    // Untuk dibaca script stamina
    public bool IsSprint => _isSprint;

    // =========================
    // UNITY FUNCTIONS
    // =========================

    private void Awake()
    {
        // Default speed
        _currentSpeed = _walkSpeed;
    }

    private void Update()
    {
        // Check ground
        CheckIsGrounded();

        // Reset gravity jika sudah di tanah
        ResetVelocityY();

        // Hitung acceleration
        CalculateAcceleration();

        // Gerakkan player
        Move();
    }

    // =========================
    // INPUT FUNCTIONS
    // =========================

    // Dipanggil dari InputManager
    public void SetMoveDirection(Vector2 inputDirection)
    {
        _movementDirection = new Vector3(
            inputDirection.x,
            0,
            inputDirection.y
        );
    }

    // Dipanggil dari InputManager & Stamina
    public void SetSprint(bool value)
    {
        _isSprint = value;
    }

    // =========================
    // GROUND CHECK
    // =========================

    private void CheckIsGrounded()
    {
        // Layer Ground
        LayerMask groundLayer =
            LayerMask.GetMask("Ground");

        // Check sphere di bawah player
        _isGrounded = Physics.CheckSphere(
            transform.position + Vector3.down * 1f,
            0.5f,
            groundLayer
        );
    }

    // =========================
    // RESET VELOCITY Y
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
            // Jika sprint
            if (_isSprint)
            {
                _currentSpeed +=
                    _acceleration *
                    Time.deltaTime;

                // Batas max sprint speed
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
                    _acceleration *
                    Time.deltaTime;

                _currentSpeed = Mathf.Clamp(
                    _currentSpeed,
                    _walkSpeed,
                    _sprintSpeed
                );
            }
        }
        else
        {
            // Jika tidak bergerak
            _currentSpeed = 0;
        }
    }

    // =========================
    // CALCULATE XZ VELOCITY
    // =========================

    private void CalculateVelocityXZ()
    {
        // Ambil transform camera
        Transform cameraTransform =
            Camera.main.transform;

        // Arah kanan camera
        Vector3 xDirection =
            _movementDirection.x *
            cameraTransform.right;

        // Arah depan camera
        Vector3 zDirection =
            _movementDirection.z *
            cameraTransform.forward;

        // Gabungkan arah
        Vector3 direction =
            xDirection + zDirection;

        // Hilangkan y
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

        // Gerakkan player
        _characterController.Move(velocity);
    }
}