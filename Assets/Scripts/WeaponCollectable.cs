using System;
using UnityEngine;

public class WeaponCollectable : MonoBehaviour
{
    [SerializeField] private WeaponBase weaponPrefab;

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
        if (other.CompareTag("Player"))
        {
            WeaponHandler weaponHandler = other.GetComponent<WeaponHandler>();

            if (weaponHandler != null)
            {
                WeaponBase weapon = GameObject.Instantiate(weaponPrefab);
                weaponHandler.EquipWeapon(weapon);

                Destroy(gameObject);
            }
        }
    }
}
