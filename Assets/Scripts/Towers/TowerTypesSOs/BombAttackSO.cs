using UnityEngine;

[CreateAssetMenu(fileName = "BombAttack", menuName = "TD/Attacks/Bomb")]
public class BombAttackSO : AttackSO
{
    [Header("Bomb Stats")]
    public float speed = 20f;
    public float hitRadius = 0.4f;

    [Header("Explosion")]
    public float splashRadius = 1.5f;
    [Range(0f, 2f)] public float splashDamageMultiplier = 1f;

    public override void Attack(Tower tower)
    {
        if (tower.Target == null) return;

        Enemy enemy = tower.Target.GetComponentInParent<Enemy>();
        if (enemy == null) return;

        Projectile bomb = ProjectilePool.Instance.Get();

        Vector3 aimPoint = tower.PredictEnemyPosition(enemy, tower.FirePoint.position, speed);
        Vector3 dir = (aimPoint - tower.FirePoint.position);
        dir.y = 0f;
        dir.Normalize();

        tower.RotationPoint.rotation = Quaternion.LookRotation(dir);
        bomb.transform.SetPositionAndRotation(tower.FirePoint.position, Quaternion.LookRotation(dir));
        bomb.Setup(dir, speed, 1, hitRadius, damage,
                   splashRadius: splashRadius,
                   splashDamageMultiplier: splashDamageMultiplier);
        bomb.gameObject.SetActive(true);
    }
}
