using Unity.VisualScripting;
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
            RaycastHit hit;
            Physics.Raycast(enemyHeadDir.transform.position, Vector3.Normalize(enemyBase.target.transform.position - transform.position), out hit, Mathf.Infinity);

            if (Vector3.Distance(transform.position, enemyBase.target.transform.position) > attackReach || !hit.collider.CompareTag("Player"))
            {
                agent.isStopped = false;
                agent.destination = enemyBase.target.transform.position;
            }
            else if (hit.collider.CompareTag("Player"))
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
            print("ranged attack success");
            attackCooldown = attackDelay;
            enemyBase.target.GetComponent<Health>().DoDamage(attackDamage);
        }
    }
}
