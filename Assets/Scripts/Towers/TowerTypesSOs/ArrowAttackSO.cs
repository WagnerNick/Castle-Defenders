using UnityEngine;

[CreateAssetMenu(fileName = "ArrowAttack", menuName = "TD/Attacks/Arrow")]
public class ArrowAttackSO : AttackSO
{
    [Header("Arrow Stats")]
    public float speed = 50f;
    public int pierce = 2;
    public float hitRadius = 0.3f;

    public override void Attack(Tower tower)
    {
        if (tower.Target == null) return;

        Enemy enemy = tower.Target.GetComponentInParent<Enemy>();
        if (enemy == null) return;

        Projectile arrow = ProjectilePool.Instance.Get();

        Vector3 aimPoint = tower.PredictEnemyPosition(enemy, tower.FirePoint.position, speed);
        Vector3 dir = (aimPoint - tower.FirePoint.position);
        dir.y = 0f;
        dir.Normalize();

        tower.RotationPoint.rotation = Quaternion.LookRotation(dir);
        arrow.transform.SetPositionAndRotation(tower.FirePoint.position, Quaternion.LookRotation(dir));
        arrow.Setup(dir, speed, pierce, hitRadius, damage, 0);
        arrow.gameObject.SetActive(true);
    }
}
