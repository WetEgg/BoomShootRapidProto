using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public Camera playerCamera;

    [SerializeField] float playerInteractionRange = 3;

    private void OnInteract()
    {
        RaycastHit hit;
        Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, playerInteractionRange);

        if(hit.collider != null && hit.collider.CompareTag("Interactable"))
        {
            DoorScript doorScript = hit.collider.GetComponent<DoorScript>();

            if(doorScript != null)
            {
                doorScript.DoorOpen = true;
                doorScript.gameObject.GetComponent<MeshRenderer>().enabled = false;
            }
            
        }
    }
}
