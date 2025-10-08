public class BulletPool : ObjectPool<Bullet>
{
    public override Bullet GetObject()
    {
        var bullet = base.GetObject();

        bullet.Hited += OnHited;

        return bullet;
    }

    private void OnHited(Bullet bullet)
    {
        bullet.Hited -= OnHited;

        PutObject(bullet);
    }
}