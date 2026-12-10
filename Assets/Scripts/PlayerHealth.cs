using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    public static PlayerHealth Instance;

    [SerializeField] private TMP_Text hpTxt;
    [SerializeField] private int startHealth;
    [SerializeField] private int health;

    public int CurrentHealth => health;

    private void Awake() => Instance = this;

    private void Start()
    {
        health = startHealth;

        hpTxt.text = "HP:" + health.ToString();
    }

    public void Damage(float damageAmount)
    {
        health -= Mathf.RoundToInt(damageAmount);
        hpTxt.text = "HP:" + health.ToString();

        if (health <= 0)
        {
            hpTxt.text = "0";
            GameManager.Instance.GameOver();
        }
    }

    public void Heal(float healAmount)
    {
        health += Mathf.RoundToInt(healAmount);
        hpTxt.text = "HP:" + health.ToString();
    }
}
