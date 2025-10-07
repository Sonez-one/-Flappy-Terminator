using System;
using UnityEngine;

public class ScoreCounter : MonoBehaviour
{
    private int _score = 0;

    public event Action<int> ScoreChanged;

    private void Start()
    {
        _score = 0;
    }

    public void Add()
    {
        _score++;

        ScoreChanged?.Invoke(_score);
    }

    public void Reset()
    {
        _score = 0;

        ScoreChanged?.Invoke(_score);
    }
}