using UnityEngine;

public class WeaponBase : MonoBehaviour
{
    public Camera playerCamera;

    [SerializeField] private Animator playerWeaponAnimController;

    [SerializeField] private float playerAttackDamage = 55;
    [SerializeField] public int weaponAmmoCount = 10;
    [SerializeField] public int weaponAmmoMaxCount = 30;

    private LayerMask layerMask;

    private bool weaponCanFire = true;

    private void Awake()
    {
        playerCamera = GetComponent<Camera>();
        layerMask = LayerMask.GetMask("Default","Enemy");
    }
     
    public void Fire()
    {
        if(!weaponCanFire || weaponAmmoCount <= 0)
        {
            return;
        }

        weaponAmmoCount -= 1;

        AmmoUIUpdate();

        weaponCanFire = false;
        playerWeaponAnimController.SetTrigger("Fire");

        RaycastHit hit;
        if(Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, Mathf.Infinity, layerMask) && hit.transform.CompareTag("Enemy"))
        {
            Health hitHealth = hit.transform.parent.GetComponent<Health>();

            if(hitHealth != null)
            {
                hitHealth.DoDamage(playerAttackDamage, transform.parent.gameObject);
            }
        }
    }

    private void WeaponRechamber()
    {
        weaponCanFire = true;
    }

    private void FirstRaise()
    {
        AmmoUIUpdate();
    }

    public void AmmoAdd(int ammoCount)
    {
        weaponAmmoCount += ammoCount;
        weaponAmmoCount = Mathf.Clamp(weaponAmmoCount, 0, weaponAmmoMaxCount);
    }

    public void AmmoUIUpdate()
    {
        if(transform.parent.parent.parent.CompareTag("Player"))
        {
            PlayerUI playerUI = transform.parent.parent.parent.GetComponent<PlayerUI>();

            if(playerUI != null )
            {
                playerUI.UpdateAmmo(weaponAmmoCount);
            }
        }
    }
}
