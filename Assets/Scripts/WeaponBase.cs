using UnityEngine;

public class WeaponBase : MonoBehaviour
{
    [SerializeField] public Camera playerCamera;

    [SerializeField] private Animator playerWeaponAnimController;

    [SerializeField] private float playerAttackDamage = 35;
    private bool canFire = true;

    private void Awake()
    {
        playerCamera = GetComponent<Camera>();
    }
     
    public void Fire()
    {
        if(!canFire)
        {
            return;
        }

        canFire = false;
        playerWeaponAnimController.SetTrigger("Fire");

        RaycastHit hit;
        if(Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit) && hit.transform.CompareTag("Enemy"))
        {
            Health hitHealth = hit.transform.parent.GetComponent<Health>();

            if(hitHealth != null)
            {
                hitHealth.DoDamage(playerAttackDamage);
            }
        }
    }

    private void WeaponRechamber()
    {
        canFire = true;
    }
}
