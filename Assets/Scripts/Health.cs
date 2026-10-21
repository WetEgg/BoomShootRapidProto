using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100;
    [SerializeField] private float health = 0;

    private void Awake()
    {
        health = maxHealth;

        if(this.CompareTag("Player"))
        {
            health = 25;
        }

        HealthUpdated();
    }

    public void DoDamage(float damage, GameObject attacker = null)
    {
        health -= damage;

        EnemyBase enemyBase = GetComponent<EnemyBase>();

        if(enemyBase != null && attacker != null)
        {
            enemyBase.target = attacker.gameObject;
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

    public void HealthUpdated()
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

    public bool CanHeal()
    {
        if(health < maxHealth)
        {
            return true;
        }

        return false;
    }
}