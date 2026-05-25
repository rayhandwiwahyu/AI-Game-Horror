using UnityEngine;

public class PlayerCharacterStamina : MonoBehaviour
{
    // =========================
    // STAMINA SETTINGS
    // =========================

    // Maximum stamina
    [SerializeField]
    private float _maxStamina = 100f;

    // Stamina cost saat sprint
    [SerializeField]
    private float _sprintStaminaCost = 20f;

    // Regenerasi stamina
    [SerializeField]
    private float _staminaRegenValue = 20f;

    // Current stamina
    private float _currentStamina;

    // =========================
    // REFERENCES
    // =========================

    [SerializeField]
    private PlayerCharacterMovement _characterMovement;

    // =========================
    // UNITY FUNCTIONS
    // =========================

    private void Awake()
    {
        // Stamina awal penuh
        _currentStamina = _maxStamina;
    }

    private void Update()
    {
        // Hitung stamina terus menerus
        CalculateStamina();
    }

    // =========================
    // STAMINA LOGIC
    // =========================

    public void CalculateStamina()
    {
        // Jika sedang sprint
        if (_characterMovement.IsSprint)
        {
            // Jika stamina masih ada
            if (_currentStamina > 0)
            {
                // Kurangi stamina
                _currentStamina -=
                    _sprintStaminaCost *
                    Time.deltaTime;
            }
            else
            {
                // Paksa berhenti sprint
                _characterMovement.SetSprint(false);
            }
        }
        else
        {
            // Regen stamina
            _currentStamina +=
                _staminaRegenValue *
                Time.deltaTime;
        }

        // Clamp stamina
        _currentStamina = Mathf.Clamp(
            _currentStamina,
            0,
            _maxStamina
        );
    }
}