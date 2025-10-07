using UnityEngine;

public class EnemyPool : ObjectPool<Enemy>
{
    [SerializeField] private BulletPool _bulletPool;
    [SerializeField] private ScoreCounter _scoreCounter;

    public override Enemy GetObject()
    {
        var enemy = base.GetObject();

        enemy.Died += OnDied;

        enemy.Init(_bulletPool);

        return enemy;
    }

    private void OnDied(Enemy enemy)
    {
        _scoreCounter.Add();

        enemy.Died -= OnDied;

        PutObject(enemy);
    }
}