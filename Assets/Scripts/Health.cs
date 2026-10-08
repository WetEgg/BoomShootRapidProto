using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100;
    private float health = 0;

    private void Awake()
    {
        health = maxHealth;
    }

    public void DoDamage(float damage)
    {
        health -= damage;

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
    }

    public void Kill()
    {
        Destroy(gameObject);
    }
}