using UnityEngine;
using UnityEngine.AI;

public class EnemyMelee : MonoBehaviour
{
    public EnemyBase enemyBase;
    public float attackReach = 1;
    public float attackDelay = 1;
    public float attackDamage = 10;
    
    private NavMeshAgent agent;
    private float attackCooldown = 0;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyBase = GetComponent<EnemyBase>();
    }

    private void Update()
    {
        if(attackCooldown > 0)
        {
            attackCooldown -= Time.deltaTime;
        }
        else
        {
            if (enemyBase.target != null)
            {
                if (Vector3.Distance(transform.position, enemyBase.target.transform.position) > attackReach)
                {
                    agent.isStopped = false;
                    agent.destination = enemyBase.target.transform.position;
                }
                else
                {
                    agent.isStopped = true;

                    Attack();
                }
            }
        }
    }

    private void Attack()
    {
        if(attackCooldown <= 0 && enemyBase.target != null)
        {
            attackCooldown = attackDelay;
            enemyBase.target.GetComponent<Health>().DoDamage(attackDamage);
        }
    }
}
