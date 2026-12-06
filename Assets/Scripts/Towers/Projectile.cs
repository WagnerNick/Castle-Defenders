using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed;
    public float hitRadius;
    public int damage;
    public float slowAmount;
    public float slowDuration;
    public float splashRadius;
    public float splashDamageMultiplier = 1f;

    private int currentPierce;
    private Vector3 direction;
    private List<Enemy> hitEnemies = new List<Enemy>();

    public void Setup(Vector3 dir, float speed, int pierce, float hitRadius, int damage, float slowAmount = 0f,
                      float splashRadius = 0f, float splashDamageMultiplier = 1f, float slowDuration = 0f)
    {
        this.speed = speed;
        this.hitRadius = hitRadius;
        this.damage = damage;
        this.slowAmount = slowAmount;
        this.slowDuration = slowDuration;
        this.splashRadius = splashRadius;
        this.splashDamageMultiplier = splashDamageMultiplier;

        currentPierce = pierce;
        direction = dir.normalized;
        transform.forward = direction;
        hitEnemies.Clear();
    }

    private void Update()
    {
        Vector3 newPos = transform.position + direction * speed * Time.deltaTime;
        newPos.y = transform.position.y;
        CheckHits(transform.position, newPos);
        transform.position = newPos;

        if (IsOutsideCameraView())
            ProjectilePool.Instance.ReturnToPool(this);
    }

    void CheckHits(Vector3 start, Vector3 end)
    {
        foreach (Enemy enemy in EnemyGrid.Instance.GetNearbyEnemies(transform.position))
        {
            if (hitEnemies.Contains(enemy)) continue;
            if (DistancePointToSegment(enemy.center.position, start, end) <= hitRadius)
                HitEnemy(enemy);
        }
    }

    void HitEnemy(Enemy enemy)
    {
        hitEnemies.Add(enemy);

        DamageEnemy(enemy, damage);
        SlowEnemy(enemy);

        if (splashRadius > 0f)
            Explode(enemy.center.position);

        currentPierce--;
        if (currentPierce <= 0)
            ProjectilePool.Instance.ReturnToPool(this);
    }

    // Splash hits everything inside splashRadius except enemies this projectile has already hit,
    // so a bomb never damages its direct target twice.
    void Explode(Vector3 center)
    {
        int splashDamage = Mathf.Max(1, Mathf.RoundToInt(damage * splashDamageMultiplier));

        foreach (Enemy enemy in EnemyGrid.Instance.GetNearbyEnemies(center))
        {
            if (hitEnemies.Contains(enemy)) continue;
            if (Vector3.Distance(enemy.center.position, center) > splashRadius) continue;

            hitEnemies.Add(enemy);
            DamageEnemy(enemy, splashDamage);
            SlowEnemy(enemy);
        }
    }

    void DamageEnemy(Enemy enemy, int amount)
    {
        enemy.GetComponentInParent<IDamageable>()?.Damage(amount);
    }

    void SlowEnemy(Enemy enemy)
    {
        if (slowAmount <= 0f) return;
        enemy.ApplySlow(slowAmount, slowDuration);
    }

    bool IsOutsideCameraView()
    {
        Vector3 vp = Camera.main.WorldToViewportPoint(transform.position);
        return vp.x < 0f || vp.x > 1f || vp.y < 0f || vp.y > 1f;
    }

    float DistancePointToSegment(Vector3 point, Vector3 a, Vector3 b)
    {
        Vector3 ab = b - a;
        float t = Mathf.Clamp01(Vector3.Dot(point - a, ab) / Vector3.Dot(ab, ab));
        return Vector3.Distance(point, a + t * ab);
    }
}
