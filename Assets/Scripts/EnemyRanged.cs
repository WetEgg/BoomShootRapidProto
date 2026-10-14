using UnityEngine;
using UnityEngine.AI;

public class EnemyRanged : MonoBehaviour
{
    public EnemyBase enemyBase;
    public float attackReach = 10;
    public float attackDelay = 2;
    public float attackDamage = 15;

    [SerializeField] protected GameObject enemyHeadDir;


    private NavMeshAgent agent;
    private float attackCooldown;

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

                LayerMask layerMask = LayerMask.GetMask("Player");
                Debug.DrawRay(enemyHeadDir.transform.position, transform.forward, Color.green);

                if (Physics.Raycast(enemyHeadDir.transform.position, Vector3.Normalize(enemyBase.target.transform.position - transform.position), Mathf.Infinity, layerMask))
                {
                    Attack();
                }
            }
        }
    }

    private void Attack()
    {
        if(attackCooldown <= 0)
        {
            print("ranged attack success");
            attackCooldown = attackDelay;
            enemyBase.target.GetComponent<Health>().DoDamage(attackDamage);
        }
    }
}
