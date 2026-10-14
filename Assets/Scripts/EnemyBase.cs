using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    public GameObject target;

    private void Update()
    {
        if(target != null)
        {
            transform.rotation = Quaternion.LookRotation(new Vector3(target.transform.position.x - transform.position.x, 0.0f, target.transform.position.z - transform.position.z));
        }
    }
}
