using UnityEngine;

public class PlayerDetection : MonoBehaviour
{
    [SerializeField] private GameObject enemyAI;
    [SerializeField] private float enemyViewAngle = 45;
    private bool targetOutOfView = false;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            EnemyMelee enemyMelee = enemyAI.GetComponent<EnemyMelee>();

            if (enemyMelee != null)
            {
                Vector3 vectorToPlayer = transform.position - other.transform.position;
                vectorToPlayer = Vector3.Normalize(vectorToPlayer);

                targetOutOfView = true;

                MonitorViewAngle(vectorToPlayer, enemyMelee, other);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(targetOutOfView)
        {
            targetOutOfView = false;
        }
    }

    private void MonitorViewAngle(Vector3 vectorToPlayer, EnemyMelee enemyMelee, Collider other)
    {
        while(targetOutOfView)
        {
            if(Vector3.Dot(transform.forward, vectorToPlayer) <= (1/360) * enemyViewAngle)
            {
                enemyMelee.target = other.gameObject;

                targetOutOfView = false;
            }
        }
    }
}
