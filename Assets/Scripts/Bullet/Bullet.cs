using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Bullet : MonoBehaviour, IInteractable
{
    [SerializeField] private CollisionHandler _collisionHandler;

    private float _speed;
    private Collider2D _collider;

    public event Action<Bullet> Hited;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
    }

    private void OnEnable()
    {
        _collisionHandler.CollisionDetected += ProcessCollision;
    }

    private void OnDisable()
    {
        _collisionHandler.CollisionDetected -= ProcessCollision;
    }

    private void Update()
    {
        transform.Translate(Vector3.right * (_speed * Time.deltaTime));
    }

    private void ProcessCollision(IInteractable interactable)
    {
        if (interactable is Player or Enemy)
        {
            Hited?.Invoke(this);
        }
    }

    public void Init(Quaternion rotation, float speed, LayerMask layerMask)
    {
        transform.rotation = rotation;
        _speed = speed;
        _collider.contactCaptureLayers = layerMask;
    }
}