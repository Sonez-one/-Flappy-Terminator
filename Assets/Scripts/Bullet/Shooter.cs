using UnityEngine;

public class Shooter : MonoBehaviour
{
    [SerializeField] private BulletPool _bulletPool;
    [SerializeField] private Transform _bulletSpawnPoint;
    [SerializeField] private LayerMask _mask;
    [SerializeField] private float _bulletSpeed;

    public void Shoot()
    {
        var bullet = _bulletPool.GetObject();
        bullet.transform.position = _bulletSpawnPoint.position;
        bullet.Init(_bulletSpawnPoint.rotation, _bulletSpeed, _mask);
    }

    public void Init(BulletPool bulletPool)
    {
        _bulletPool = bulletPool;
    }
}