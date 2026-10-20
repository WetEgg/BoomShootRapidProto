using System;
using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [SerializeField] private int pickupAmmoAmount = 5;

    [SerializeField] private float rotationSpeed = 90;
    [SerializeField] private float yPosOscillation = 0.1f;

    private float yStartPosition;

    private void Awake()
    {
        yStartPosition = transform.position.y;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        float newY = yStartPosition + MathF.Sin(Time.time) * yPosOscillation;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            WeaponBase weaponBase = other.GetComponentInChildren<WeaponBase>();

            if(weaponBase != null && weaponBase.weaponAmmoCount < weaponBase.weaponAmmoMaxCount)
            {
                weaponBase.AmmoAdd(pickupAmmoAmount);

                PlayerUI playerUI = other.GetComponent<PlayerUI>();

                if(playerUI != null )
                {
                    playerUI.UpdateAmmo(weaponBase.weaponAmmoCount);
                }

                Destroy(gameObject);
            }
        }
    }
}
