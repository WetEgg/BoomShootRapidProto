using UnityEngine;

public class WeaponHandler : MonoBehaviour
{
    [SerializeField] private Transform weaponAnchor;
    [SerializeField] private Camera playerCamera;

    private WeaponBase equippedWeapon;

    private void OnAttack()
    {
        if(equippedWeapon != null)
        {
            equippedWeapon.Fire();
        }
    }

    public void EquipWeapon(WeaponBase weapon)
    {
        equippedWeapon = weapon;

        weapon.transform.parent = weaponAnchor;
        weapon.transform.position = weaponAnchor.position;
        weapon.transform.rotation = weaponAnchor.rotation;
        weapon.transform.localScale = weaponAnchor.localScale;
        weapon.playerCamera = playerCamera;
        weapon.AmmoUIUpdate();
    }
}
