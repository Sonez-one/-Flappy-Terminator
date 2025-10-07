using System;
using UnityEngine;

public class Player : MonoBehaviour, IInteractable
{
    [SerializeField] private InputReciever _inputReciever;
    [SerializeField] private PlayerMover _playerMover;
    [SerializeField] private CollisionHandler _collisionHandler;
    [SerializeField] private ScoreCounter _scoreCounter;
    [SerializeField] private Shooter _shooter;

    public event Action GameOver;

    private void OnEnable()
    {
        _inputReciever.Tapped += OnTaped;
        _inputReciever.ShootButtonPressed += OnShootButtonPressed;
        _collisionHandler.CollisionDetected += ProcessCollision;
    }

    private void OnDisable()
    {
        _inputReciever.Tapped -= OnTaped;
        _inputReciever.ShootButtonPressed -= OnShootButtonPressed;
        _collisionHandler.CollisionDetected -= ProcessCollision;
    }

    private void Update()
    {
        _inputReciever.ReadInput();
        _playerMover.RotateToMin();
    }

    private void OnTaped()
    {
        _playerMover.Move();
        _playerMover.RotateToMax();
    }

    private void OnShootButtonPressed()
    {
        _shooter.Shoot();
    }

    private void ProcessCollision(IInteractable interactable)
    {
        if (interactable is Ground or Enemy or Bullet)
            GameOver?.Invoke();
    }

    public void Reset()
    {
        _playerMover.Reset();
        _scoreCounter.Reset();
    }
}