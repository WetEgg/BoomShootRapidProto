using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Animator playerWeaponAnimController;

    [SerializeField] private float playerAttackDamage = 35;
    private bool canFire = true;
     
    public void Fire()
    {
        if(!canFire)
        {
            return;
        }

        canFire = false;
        playerWeaponAnimController.SetTrigger("Fire");

        RaycastHit hit;
        if(Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit))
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
