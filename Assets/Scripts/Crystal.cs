using System;
using System.Collections;
using UnityEngine;

public class Crystal : MonoBehaviour
{
    [SerializeField] private int _points = 1;
    [SerializeField] private float _speedBoostDuration = 0f;
    [SerializeField] private float _lifetime = 10f;
    [SerializeField] private float _blinkDuration = 2f;
    [SerializeField] private float _growDuration = 0.5f;
    [SerializeField] private float _rotationSpeed = 90f;

    public event Action<Crystal> Destroyed;

    public int Points => _points;
    public float SpeedBoostDuration => _speedBoostDuration;

    private Vector3 _targetScale;
    private Renderer _renderer;
    private float _lifeTimer;
    private bool _isCollected;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _targetScale = transform.localScale;
        transform.localScale = Vector3.zero;
    }

    private void Start()
    {
        _lifeTimer = _lifetime;
        StartCoroutine(GrowRoutine());
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, _rotationSpeed * Time.deltaTime, Space.World);

        _lifeTimer -= Time.deltaTime;

        if (_lifeTimer <= _blinkDuration)
        {
            float blink = Mathf.PingPong(Time.time * 10f, 1f);
            _renderer.enabled = blink > 0.5f;
        }

        if (_lifeTimer <= 0f && !_isCollected)
        {
            Expire();
        }
    }

    private IEnumerator GrowRoutine()
    {
        float elapsed = 0f;
        while (elapsed < _growDuration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = Vector3.Lerp(Vector3.zero, _targetScale, elapsed / _growDuration);
            yield return null;
        }
        transform.localScale = _targetScale;
    }

    public void Collect()
    {
        if (_isCollected) return;
        _isCollected = true;
        Destroyed?.Invoke(this);
        Destroy(gameObject);
    }

    private void Expire()
    {
        _isCollected = true;
        Destroyed?.Invoke(this);
        Destroy(gameObject);
    }
}