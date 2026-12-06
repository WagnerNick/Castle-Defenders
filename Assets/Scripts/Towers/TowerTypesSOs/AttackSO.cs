using UnityEngine;

public abstract class AttackSO : ScriptableObject
{
    [Header("Base Stats")]
    public int damage = 1;

    /// <summary>
    /// Towers only fire while they have a live target. Override and return false for attacks
    /// that don't act on a single enemy (auras, ground effects) so the tower fires on its
    /// cooldown instead, with Tower.Target left null.
    /// </summary>
    public virtual bool RequiresTarget => true;

    public abstract void Attack(Tower tower);
}
