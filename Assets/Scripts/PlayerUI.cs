using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] TextMeshProUGUI ammoText;

    public void UpdateHealth(float healthAmount)
    {
        healthText.text = "Health: " + healthAmount;
    }

    public void UpdateAmmo(float ammoAmount)
    {
        ammoText.text = "Ammo: " + ammoAmount;
    }
}
