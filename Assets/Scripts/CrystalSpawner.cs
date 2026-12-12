using System.Collections;
using UnityEngine;

public class CrystalSpawner : MonoBehaviour
{
    [SerializeField] private Transform _spawnArea;
    [SerializeField] private Vector3 _spawnAreaSize = new Vector3(10f, 1f, 10f);
    [SerializeField] private GameObject _crystalPrefab;
    [SerializeField] private GameObject _goldenCrystalPrefab;
    [SerializeField] private float _spawnInterval = 2f;
    [SerializeField] private int _maxCrystalCount = 5;
    [SerializeField] private float _goldenChance = 0.2f;
    [SerializeField] private Round _round;

    private int _currentCrystalCount;
    private Coroutine _spawnCoroutine;
    private bool _isSpawning = true;

    private void OnEnable()
    {
        _round.RoundEnded += StopSpawning;
    }

    private void OnDisable()
    {
        _round.RoundEnded -= StopSpawning;
    }

    private void Start()
    {
        _spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (_isSpawning)
        {
            yield return new WaitForSeconds(_spawnInterval);
            if (_currentCrystalCount < _maxCrystalCount)
            {
                SpawnCrystal();
            }
        }
    }

    private void SpawnCrystal()
    {
        Vector3 localPoint = new Vector3(
            Random.Range(-_spawnAreaSize.x / 2f, _spawnAreaSize.x / 2f),
            0f,
            Random.Range(-_spawnAreaSize.z / 2f, _spawnAreaSize.z / 2f));

        Vector3 worldPoint = _spawnArea.TransformPoint(localPoint);

        GameObject prefab = Random.value < _goldenChance ? _goldenCrystalPrefab : _crystalPrefab;
        GameObject crystalObject = Instantiate(prefab, worldPoint, Quaternion.identity);
        Crystal crystal = crystalObject.GetComponent<Crystal>();
        crystal.Destroyed += OnCrystalDestroyed;
        _currentCrystalCount++;
    }

    private void OnCrystalDestroyed(Crystal crystal)
    {
        crystal.Destroyed -= OnCrystalDestroyed;
        _currentCrystalCount--;
    }

    private void StopSpawning()
    {
        _isSpawning = false;
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
            _spawnCoroutine = null;
        }
    }
}