using UnityEngine;

public class ObjectRemover : MonoBehaviour
{
    [SerializeField] private EnemyPool _enemyPool;
    [SerializeField] private BulletPool _bulletPool;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Enemy enemy))
        {
            _enemyPool.PutObject(enemy);
        }

        else if (collision.TryGetComponent(out Bullet bullet))
        {
            _bulletPool.PutObject(bullet);
        }
    }
}