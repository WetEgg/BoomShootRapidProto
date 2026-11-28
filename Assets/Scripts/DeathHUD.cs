using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathHUD : MonoBehaviour
{
    public void Respawn()
    {
        SceneManager.LoadScene("Lvl1");
    }
}
