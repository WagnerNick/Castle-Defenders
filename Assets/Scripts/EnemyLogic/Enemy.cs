using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] public PathDataSO path;
    public Transform center;
    public float speed = 1f;
    public float damage = 1f;

    [HideInInspector] public int target;
    [HideInInspector] public float pathProgress;
    [HideInInspector] public Vector2Int currentCell;

    private Vector3 lastPos;
    private float slowAmount;
    private float slowEndTime;

    public bool IsSlowed => slowAmount > 0f && Time.time < slowEndTime;

    /// <summary>Speed after any active slow. Towers lead their shots with this, not speed.</summary>
    public float CurrentSpeed => IsSlowed ? speed * (1f - slowAmount) : speed;

    /// <summary>
    /// A stronger slow replaces a weaker one; a weaker slow only refreshes the duration of the
    /// stronger one already running, so stacking mage towers never fully stops an enemy.
    /// </summary>
    public void ApplySlow(float amount, float duration)
    {
        if (amount <= 0f || duration <= 0f) return;

        amount = Mathf.Clamp01(amount);

        if (!IsSlowed || amount > slowAmount)
            slowAmount = amount;

        slowEndTime = Mathf.Max(slowEndTime, Time.time + duration);
    }

    private void OnEnable()
    {
        transform.position = path.cell[0];
        target = 1;
        pathProgress = 0f;
        lastPos = transform.position;
        slowAmount = 0f;
        slowEndTime = 0f;

        EnemyGrid.Instance.AddEnemy(this);
        EnemyManager.Instance.RegisterEnemy(this);
    }

    private void OnDisable()
    {
        EnemyGrid.Instance.RemoveEnemy(this);
        EnemyManager.Instance.UnregisterEnemy(this);
    }

    private void Update()
    {
        if (GameManager.Instance.gameIsEnded)
        {
            EnemyPool.Instance.ReturnToPool(this);
            return;
        }
        if (target <= path.cell.Count - 1)
        {
            transform.position = Vector3.MoveTowards(transform.position, path.cell[target], CurrentSpeed * Time.deltaTime);

            float moved = Vector3.Distance(transform.position, lastPos);
            pathProgress += moved;
            lastPos = transform.position;

            if (Vector3.Distance(transform.position, path.cell[target]) < 0.0001f)
            {
                target++;
            }
            EnemyGrid.Instance.UpdateEnemy(this);
        }
        else
        {
            EnemyPool.Instance.ReturnToPool(this);
            PlayerHealth.Instance.Damage(damage);
        }
    }
}
