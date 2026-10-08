using UnityEngine;
using UnityEngine.AI;

public class EnemyMelee : MonoBehaviour
{
    public GameObject target;
    public float attackReach = 1;
    public float attackDelay = 1;
    public float attackDamage = 10;
    
    private NavMeshAgent agent;
    private float attackCooldown;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if(attackCooldown > 0)
        {
            attackCooldown -= Time.deltaTime;
        }

        if (target != null)
        {
            if (Vector3.Distance(transform.position, target.transform.position) > attackReach)
            {
                agent.isStopped = false;
                agent.destination = target.transform.position;
            }
            else
            {
                agent.isStopped = true;

                Attack();
            }
        }
    }

    private void Attack()
    {
        if(attackCooldown <= 0)
        {
            attackCooldown = attackDelay;
            target.GetComponent<Health>().DoDamage(attackDamage);
        }
    }
}
