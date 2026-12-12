using System.Collections;
using UnityEngine;

public class AlarmLamp : MonoBehaviour
{
    [SerializeField] private SecurityCamera _securityCamera;
    [SerializeField] private float _alarmDuration = 3f;
    [SerializeField] private float _blinkFrequency = 5f;
    [SerializeField] private Color _alarmColor = Color.red;

    private Renderer _renderer;
    private Color _defaultColor;
    private Coroutine _alarmCoroutine;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _defaultColor = _renderer.material.color;
    }

    private void OnEnable()
    {
        _securityCamera.PlayerDetected += StartAlarm;
    }

    private void OnDisable()
    {
        _securityCamera.PlayerDetected -= StartAlarm;
    }

    private void StartAlarm()
    {
        if (_alarmCoroutine != null)
        {
            StopCoroutine(_alarmCoroutine);
        }
        _alarmCoroutine = StartCoroutine(AlarmRoutine());
    }

    private IEnumerator AlarmRoutine()
    {
        float elapsed = 0f;
        while (elapsed < _alarmDuration)
        {
            _renderer.material.color = _alarmColor;
            yield return new WaitForSeconds(1f / _blinkFrequency);
            _renderer.material.color = _defaultColor;
            yield return new WaitForSeconds(1f / _blinkFrequency);
            elapsed += 2f / _blinkFrequency;
        }
        _renderer.material.color = _defaultColor;
        _alarmCoroutine = null;
    }
}