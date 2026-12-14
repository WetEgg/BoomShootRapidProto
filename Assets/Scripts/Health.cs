using UnityEngine;
using UnityEngine.InputSystem;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100;
    [SerializeField] private float health = 0;

    [SerializeField] private GameObject deathHUDPrefab;

    private bool isDead = false;

    public DoorScript doorTriggerCurrent;

    private void Awake()
    {
        health = maxHealth;
        HealthUpdated();
    }

    public void DoDamage(float damage, GameObject attacker = null)
    {
        health -= damage;

        HitDetection hitDetection = GetComponent<HitDetection>();

        if (hitDetection != null)
        {
            hitDetection.TookDamage();
        }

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
        if(isDead)
        {
            return;
        }

        isDead = true;

        if(transform.CompareTag("Player"))
        {
            Cursor.lockState = CursorLockMode.None;
            GetComponent<PlayerInput>().enabled = false;
            GameObject deathHUD = Instantiate(deathHUDPrefab, transform.position, Quaternion.identity);
        }
        else
        {
            if(doorTriggerCurrent != null)
            {
                doorTriggerCurrent.DoorOpen--;
            }

            Destroy(gameObject);
        }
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