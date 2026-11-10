using UnityEngine;

[CreateAssetMenu(fileName = "EnemyType", menuName = "TD/Enemy Type")]
public class EnemyTypeSO : ScriptableObject
{
    [Header("Identity")]
    public string enemyName = "Red";
    public Color color = Color.red;

    [Header("Stats")]
    public int health = 1;
    public float speed = 1f;
    public float damage = 1f;
    public float scale = 1f;

    [Header("On Hit")]
    //null = death on hit
    public EnemyTypeSO diesInto;
}
