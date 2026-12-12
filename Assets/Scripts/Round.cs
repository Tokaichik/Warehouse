using System;
using System.Collections;
using UnityEngine;

public class Round : MonoBehaviour
{
    [SerializeField] private float _roundDuration = 60f;
    [SerializeField] private PlayerController _player;

    public event Action RoundEnded;

    private int _score;
    private Coroutine _timerCoroutine;

    private void OnEnable()
    {
        _player.CrystalCollected += AddScore;
    }

    private void OnDisable()
    {
        _player.CrystalCollected -= AddScore;
    }

    private void Start()
    {
        _timerCoroutine = StartCoroutine(TimerRoutine());
    }

    private IEnumerator TimerRoutine()
    {
        float timeRemaining = _roundDuration;
        while (timeRemaining > 0f)
        {
            yield return new WaitForSeconds(1f);
            timeRemaining -= 1f;
            Debug.Log($"Осталось времени: {timeRemaining}");
        }

        Debug.Log($"Итоговый счёт: {_score}");
        RoundEnded?.Invoke();
        _timerCoroutine = null;
    }

    private void AddScore(int points)
    {
        _score += points;
        Debug.Log($"Счёт: {_score}");
    }
}