using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100;
    private float health = 0;

    private void Awake()
    {
        health = maxHealth;
    }

    public void DoDamage(float damage, GameObject attacker = null)
    {
        health -= damage;

        EnemyBase enemyBase = GetComponent<EnemyBase>();

        if(enemyBase != null && attacker != null)
        {
            enemyBase.target = attacker;
        }

        HealthUpdated();

        if(health <= 0)
        {
            Kill();
        }
    }

    public void Heal(float healthHealed)
    {
        health += healthHealed;

        if(health > maxHealth)
        {
            health = maxHealth;
        }

        HealthUpdated();
    }

    public void Kill()
    {
        Destroy(gameObject);
    }

    private void HealthUpdated()
    {
        if(this.CompareTag("Player"))
        {
            PlayerUI playerUI = GetComponent<PlayerUI>();

            if(playerUI != null )
            {
                playerUI.UpdateHealth(health);
            }
        }
    }
}