using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEnd : MonoBehaviour
{
    [SerializeField] private GameObject levelEndHUDPrefab;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Cursor.lockState = CursorLockMode.None;
            GameObject levelEndHUD = Instantiate(levelEndHUDPrefab, other.transform.position, Quaternion.identity);
        }
    }

    public void ReloadGame()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
