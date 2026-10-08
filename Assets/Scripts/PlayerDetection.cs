using UnityEngine;

public class PlayerDetection : MonoBehaviour
{
    protected EnemyMelee enemyMelee;
    protected EnemyRanged enemyRanged;
    protected Collider detectedPlayer = null;
    private Vector3 vectorToPlayer;

    [SerializeField] private GameObject enemyAI;
    [SerializeField] private float enemyViewAngle = 45;

    private void Awake()
    {
        enemyMelee = enemyAI.GetComponent<EnemyMelee>();
        enemyRanged = enemyAI.GetComponent<EnemyRanged>();
    }

    private void Update()
    {
        if(detectedPlayer != null)
        {
            vectorToPlayer = transform.position - detectedPlayer.transform.position;
            vectorToPlayer = Vector3.Normalize(vectorToPlayer);

            if(Vector3.Dot(transform.forward, vectorToPlayer) <= (1/360) * enemyViewAngle)
            {
                enemyMelee.target = detectedPlayer.gameObject;
                enemyRanged.target = detectedPlayer.gameObject;
                detectedPlayer = null;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            if (enemyMelee != null)
            {
                detectedPlayer = other;
            }

            if (enemyRanged != null)
            {
                detectedPlayer = other;
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        detectedPlayer = null;
    }
}
