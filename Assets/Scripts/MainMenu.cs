using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    public void LoadLevel()
    {
        SceneManager.LoadScene("Lvl1"); 
    }

    
}
