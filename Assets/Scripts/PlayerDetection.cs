using UnityEngine;

public class PlayerDetection : MonoBehaviour
{
    protected EnemyBase enemyBase;
    protected Collider detectedPlayer = null;
    private Vector3 vectorToPlayer;

    [SerializeField] private GameObject enemyAI;
    [SerializeField] private float enemyViewAngle = 45;

    private void Awake()
    {
        enemyBase = enemyAI.GetComponent<EnemyBase>();
    }

    private void Update()
    {
        if(detectedPlayer != null)
        {
            vectorToPlayer = transform.position - detectedPlayer.transform.position;
            vectorToPlayer = Vector3.Normalize(vectorToPlayer);

            if(Vector3.Dot(transform.forward, vectorToPlayer) <= (1/360) * enemyViewAngle)
            {
                enemyBase.target = detectedPlayer.gameObject;
                detectedPlayer = null;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            if (enemyBase != null)
            {
                detectedPlayer = other;
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if(Vector3.Dot(transform.forward, vectorToPlayer) > (1/360) * enemyViewAngle)
        {
            detectedPlayer = null;
        }
        
    }
}
