using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour,IInteractable
{
    private readonly float _delay = 2f;

    [SerializeField] private CollisionHandler _collisionHandler;
    [SerializeField] private Shooter _shooter;

    public event Action<Enemy> Died;

    private void OnEnable()
    {
        _collisionHandler.CollisionDetected += ProcessCollision;

        StartCoroutine(Shoot());
    }

    private void OnDisable()
    {
        _collisionHandler.CollisionDetected -= ProcessCollision;
    }

    public void Init(BulletPool bulletPool)
    {
        _shooter.Init(bulletPool);
    }

    private void ProcessCollision(IInteractable interactable)
    {
        if (interactable is Bullet)
        {
            Died?.Invoke(this);
        }
    }

    private IEnumerator Shoot()
    {
        var wait = new WaitForSeconds(_delay);

        while (enabled)
        {
            yield return wait;

            _shooter.Shoot();
        }
    }
}