using UnityEngine;

[CreateAssetMenu(fileName = "MageAttack", menuName = "TD/Attacks/Mage")]
public class MageAttackSO : AttackSO
{
    [Header("Bolt Stats")]
    public float speed = 30f;
    public float hitRadius = 0.5f;

    [Header("Frost")]
    [Range(0f, 0.95f)] public float slowAmount = 0.4f;
    public float slowDuration = 1.5f;

    public override void Attack(Tower tower)
    {
        if (tower.Target == null) return;

        Enemy enemy = tower.Target.GetComponentInParent<Enemy>();
        if (enemy == null) return;

        Projectile bolt = ProjectilePool.Instance.Get();

        Vector3 aimPoint = tower.PredictEnemyPosition(enemy, tower.FirePoint.position, speed);
        Vector3 dir = (aimPoint - tower.FirePoint.position);
        dir.y = 0f;
        dir.Normalize();

        tower.RotationPoint.rotation = Quaternion.LookRotation(dir);
        bolt.transform.SetPositionAndRotation(tower.FirePoint.position, Quaternion.LookRotation(dir));
        bolt.Setup(dir, speed, 1, hitRadius, damage, slowAmount: slowAmount, slowDuration: slowDuration);
        bolt.gameObject.SetActive(true);
    }
}
