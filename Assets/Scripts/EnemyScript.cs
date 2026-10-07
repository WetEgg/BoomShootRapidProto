using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    //Stats
    protected float enemyHealth;
    public float enemyMaxHealth;
    public float enemyMoveSpeed;
    public float enemyViewDistance;
    public float enemyViewAngle;
    public float enemyAttackDamage;
    public float enemyAttackSpeed;
    public float enemyAttackLastTime;

    protected Rigidbody enemyRigidbody;

    //Player
    protected GameObject player;
    protected bool forceTargetPlayer = false;
    protected float forceTargetPlayerStartTime;
    public float forceTargetPlayerDuration;

    //Visibility Check
    RaycastHit hit;

    private bool PlayerWasSeen = false;

    private void Start()
    {
        enemyHealth = enemyMaxHealth;
        UpdateEnemyViewAngle(enemyViewAngle);
        enemyAttackLastTime = Time.time;

        enemyRigidbody = GetComponent<Rigidbody>();

        player = GameObject.FindWithTag("Player");
    }

    private void Update()
    {
        Physics.Raycast(transform.position, Vector3.Normalize(player.transform.position - transform.position), out hit, enemyViewDistance);

        if (Vector3.Distance(player.transform.position, transform.position) <= enemyViewDistance && hit.transform.CompareTag("Player") || forceTargetPlayer)
        {
            Vector3 vectorToPlayer = transform.position - player.transform.position;
            vectorToPlayer = Vector3.Normalize(vectorToPlayer);

            if (Vector3.Dot(transform.forward, vectorToPlayer) <= enemyViewAngle || forceTargetPlayer)
            {
                Vector3 targetPostition = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
                transform.LookAt(targetPostition);

                Vector3 movementVector = new Vector3(0, 0, 0) + new Vector3(0, enemyRigidbody.linearVelocity.y, 0) + transform.forward * enemyMoveSpeed;
                enemyRigidbody.linearVelocity = movementVector;

                if (!forceTargetPlayer)
                {
                    PlayerWasSeen = true;
                }
            }
        }
        else if (PlayerWasSeen) //This allows the ai to follow the player if they go behind a wall for a short duration, then they will stop tracking
        {
            PlayerWasSeen = false;
            ForceTargetPlayer();
        }

        if (forceTargetPlayer)
        {
            if (Time.time - forceTargetPlayerStartTime >= forceTargetPlayerDuration)
            {
                forceTargetPlayer = false;
            }
        }
    }

    public void UpdateEnemyHealth(float amountToAdd)
    {
        enemyHealth += amountToAdd;
        enemyHealth = Mathf.Clamp(enemyHealth, 0, enemyMaxHealth);

        if (enemyHealth == 0)
        {
            //GameManager.Instance.enemiesKilled += 1;
            //player.GetComponent<PlayerScript>().UpdatePlayerScore();

            Destroy(gameObject);
        }

        //Target player when damaged
        if (amountToAdd < 0)
        {
            ForceTargetPlayer();
        }
    }

    public void ForceTargetPlayer()
    {
        forceTargetPlayer = true;
        forceTargetPlayerStartTime = Time.time;
    }

    //We update the viewangle initially and in future in order to get the dot applicable value of the angle (0-1) from the real 0-360 angle used to calculate if the enemy can see the player
    public void UpdateEnemyViewAngle(float newViewAngle)
    {
        enemyViewAngle = (1 / 360) * newViewAngle;
    }
}
