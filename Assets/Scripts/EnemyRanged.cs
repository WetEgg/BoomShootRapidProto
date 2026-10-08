using UnityEngine;
using UnityEngine.AI;

public class EnemyRanged : MonoBehaviour
{
    public GameObject target;
    public float attackReach = 10;
    public float attackDelay = 2;
    public float attackDamage = 15;
    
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
            print("target is valid");
            if (Vector3.Distance(transform.position, target.transform.position) > attackReach)
            {
                print("distance: ");
                print(Vector3.Distance(transform.position, target.transform.position) > attackReach);

                agent.isStopped = false;
                agent.destination = target.transform.position;
            }
            else
            {
                LayerMask layerMask = LayerMask.GetMask("Player");
                GameObject enemyHeadDir = transform.GetChild(0).GetChild(0).GetChild(0).gameObject;

                if(Physics.Raycast(enemyHeadDir.transform.position, enemyHeadDir.transform.forward, Mathf.Infinity, layerMask))
                {
                    agent.isStopped = true;
                    agent.destination = transform.position;

                    Attack();
                }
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
