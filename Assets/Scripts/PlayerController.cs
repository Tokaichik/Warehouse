using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _baseSpeed = 5f;
    [SerializeField] private float _dashForce = 15f;
    [SerializeField] private float _dashDuration = 0.2f;
    [SerializeField] private float _dashCooldown = 2f;
    [SerializeField] private float _speedBoostMultiplier = 1.5f;
    [SerializeField] private Round _round;

    public event Action<int> CrystalCollected;

    private PlayerControls _controls;
    private Rigidbody _rigidbody;
    private Vector2 _moveInput;
    private Vector3 _dashDirection;
    private float _dashTimer;
    private float _dashCooldownTimer;
    private float _speedBoostTimer;
    private bool _isControlEnabled = true;
    private bool _isDashing;

    private void Awake()
    {
        _controls = new PlayerControls();
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        _controls.Gameplay.Enable();
        _controls.Gameplay.Move.performed += OnMove;
        _controls.Gameplay.Move.canceled += OnMove;
        _controls.Gameplay.Dash.performed += OnDash;
        
        if (_round != null) _round.RoundEnded += StopControl;
    }

    private void OnDisable()
    {
        _controls.Gameplay.Move.performed -= OnMove;
        _controls.Gameplay.Move.canceled -= OnMove;
        _controls.Gameplay.Dash.performed -= OnDash;
        
        if (_round != null) _round.RoundEnded -= StopControl;
        _controls.Gameplay.Disable();
    }

    private void Update()
    {
        if (_dashCooldownTimer > 0f) _dashCooldownTimer -= Time.deltaTime;
        if (_speedBoostTimer > 0f) _speedBoostTimer -= Time.deltaTime;
        if (_dashTimer > 0f)
        {
            _dashTimer -= Time.deltaTime;
            if (_dashTimer <= 0f) _isDashing = false;
        }
    }

    private void FixedUpdate()
    {
        if (!_isControlEnabled) return;

        if (_isDashing)
        {
            _rigidbody.linearVelocity = _dashDirection * _dashForce;
            return;
        }

        Vector3 direction = new Vector3(_moveInput.x, 0f, _moveInput.y).normalized;
        float currentSpeed = _baseSpeed * (_speedBoostTimer > 0f ? _speedBoostMultiplier : 1f);
        _rigidbody.linearVelocity = new Vector3(direction.x * currentSpeed, _rigidbody.linearVelocity.y, direction.z * currentSpeed);
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
        
    }

    private void OnDash(InputAction.CallbackContext context)
    {
        if (!_isControlEnabled || _dashCooldownTimer > 0f || _isDashing) return;

        Vector3 inputDirection = new Vector3(_moveInput.x, 0f, _moveInput.y).normalized;
        _dashDirection = inputDirection == Vector3.zero ? transform.forward : inputDirection;
        _isDashing = true;
        _dashTimer = _dashDuration;
        _dashCooldownTimer = _dashCooldown;
    }

    public void ApplySpeedBoost(float duration)
    {
        _speedBoostTimer = duration;
    }

    public void StopControl()
    {
        _isControlEnabled = false;
        _rigidbody.linearVelocity = Vector3.zero;
    }

    private void OnTriggerEnter(Collider other)
    {
        Crystal crystal = other.GetComponent<Crystal>();
        if (crystal == null) return;

        int points = crystal.Points;
        float boost = crystal.SpeedBoostDuration;
        if (boost > 0f) ApplySpeedBoost(boost);
        CrystalCollected?.Invoke(points);
        crystal.Collect();
    }
}