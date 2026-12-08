using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private Renderer enemyRenderer;
    [SerializeField] private int colorMaterialIndex = 0;

    private EnemyTypeSO initialType;
    private EnemyTypeSO currentType;
    private int currentHealth;
    private static int totalHits = 0;
    private MaterialPropertyBlock propertyBlock;

    private Enemy enemy;

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();
        enemy = GetComponent<Enemy>();
    }

    private void OnEnable()
    {
        if (initialType != null)
            ApplyType(initialType);
    }

    public void Damage(float damageAmount)
    {
        float overflow = damageAmount - currentHealth;
        currentHealth -= Mathf.RoundToInt(damageAmount);
        PlayerMoney.Instance.ChangeMoney(1, true);

        if (currentHealth <= 0)
        {
            Hit(overflow);
        }
    }

    public void Heal(float healAmount)
    {
        currentHealth = Mathf.Min(currentHealth + Mathf.RoundToInt(healAmount), currentType.health);
    }

    void Hit(float overflowDamage)
    {
        if (currentType.diesInto != null)
        {
            ApplyType(currentType.diesInto);
            if (overflowDamage > 0)
                Damage(overflowDamage);
        }
        else
        {
            totalHits++;
            EnemyPool.Instance.ReturnToPool(enemy);
        }
    }

    public void SetInitialType(EnemyTypeSO type)
    {
        initialType = type;
    }

    void ApplyType(EnemyTypeSO type)
    {
        currentType = type;
        currentHealth = type.health;

        enemy.speed = type.speed;
        enemy.damage = type.damage;

        if (enemyRenderer != null)
        {
            enemyRenderer.GetPropertyBlock(propertyBlock, colorMaterialIndex);
            propertyBlock.SetColor("_BaseColor", type.color);
            enemyRenderer.SetPropertyBlock(propertyBlock, colorMaterialIndex);

            enemyRenderer.transform.localScale = Vector3.one * type.scale;
        }
    }
}
