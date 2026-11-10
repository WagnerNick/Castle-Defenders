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
        Enemy enemy = tower.Target.GetComponentInParent<Enemy>();
        if (enemy == null) return;

        Projectile arrow = ProjectilePool.Instance.Get();

        Vector3 aimPoint = tower.PredictEnemyPosition(enemy, tower.FirePoint.position, tower.RuntimeProjSpeed);
        Vector3 dir = (aimPoint - tower.FirePoint.position);
        dir.y = 0f;
        dir.Normalize();

        tower.RotationPoint.rotation = Quaternion.LookRotation(dir);
        arrow.transform.SetPositionAndRotation(tower.FirePoint.position, Quaternion.LookRotation(dir));
        arrow.Setup(dir, tower.RuntimeProjSpeed, tower.RuntimePierce, hitRadius, tower.RuntimeDamage, 0);
        arrow.gameObject.SetActive(true);
    }
}
