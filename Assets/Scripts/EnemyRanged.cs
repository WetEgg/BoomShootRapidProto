using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class EnemyRanged : MonoBehaviour
{
    private EnemyBase enemyBase;
    [SerializeField] private float attackReach = 10;
    [SerializeField] private float attackDelay = 2;
    [SerializeField] private float attackDamage = 15;
    [SerializeField] private float attackRangeLoseInterestRange = 15;
    [SerializeField] private float attackRangeLoseInterestCooldownMax = 1;
    [SerializeField] private float attackRangeLoseInterestCooldownCurrent;

    [SerializeField] protected GameObject enemyHeadDir;

    [SerializeField] private List<Vector3> patrolPoints;
    private int patrolPointCurrent;

    private NavMeshAgent agent;
    private float attackCooldown;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyBase = GetComponent<EnemyBase>();

        patrolPointCurrent = 0;

        if(patrolPoints.Count == 0)
        {
            patrolPoints.Add(transform.position);
        }

        attackRangeLoseInterestCooldownCurrent = attackRangeLoseInterestCooldownMax;
    }

    private void Update()
    {
        if(attackCooldown > 0)
        {
            attackCooldown -= Time.deltaTime;
        }

        if (enemyBase.target != null && attackRangeLoseInterestCooldownCurrent > 0)
        {
            attackRangeLoseInterestCooldownCurrent -= Time.deltaTime;
        }

        if(enemyBase.target == null || Vector3.Distance(transform.position, enemyBase.target.transform.position) <= attackRangeLoseInterestRange)
        {
            attackRangeLoseInterestCooldownCurrent = attackRangeLoseInterestCooldownMax;
        }

        if (enemyBase.target != null && attackRangeLoseInterestCooldownCurrent <= 0)
        {
            enemyBase.target = null;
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
            else if (Vector3.Distance(transform.position, enemyBase.target.transform.position) <= attackReach && hit.collider.CompareTag("Player"))
            {
                agent.isStopped = true;

                Attack();
            }
        }
        else
        {
            agent.destination = patrolPoints[patrolPointCurrent];

            if(Vector3.Distance(transform.position, agent.destination) <= 1)
            {
                patrolPointCurrent += 1;

                if(patrolPointCurrent > patrolPoints.Count - 1)
                {
                    patrolPointCurrent = 0;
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
