using System;
using System.Collections;
using UnityEngine;

public class SecurityCamera : MonoBehaviour
{
    [SerializeField] private float _rotationSpeed = 30f;
    [SerializeField] private float _patrolAngle = 45f;
    [SerializeField] private float _pauseDuration = 1f;

    public event Action PlayerDetected;

    private Quaternion _startRotation;
    private Coroutine _patrolCoroutine;
    private bool _isEnabled = true;

    private void Awake()
    {
        _startRotation = transform.rotation;
    }

    private void Start()
    {
        _patrolCoroutine = StartCoroutine(PatrolRoutine());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            _isEnabled = !_isEnabled;
        }
    }

    public void DetectPlayer()
    {
        if (_isEnabled)
        {
            PlayerDetected?.Invoke();
        }
    }

    private IEnumerator PatrolRoutine()
    {
        while (true)
        {
            yield return RotateTo(_startRotation * Quaternion.Euler(0f, _patrolAngle, 0f));
            yield return new WaitForSeconds(_pauseDuration);
            yield return RotateTo(_startRotation * Quaternion.Euler(0f, -_patrolAngle, 0f));
            yield return new WaitForSeconds(_pauseDuration);
        }
    }

    private IEnumerator RotateTo(Quaternion targetRotation)
    {
        while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
        {
            if (_isEnabled)
            {
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    _rotationSpeed * Time.deltaTime);
            }
            yield return null;
        }
    }
}
