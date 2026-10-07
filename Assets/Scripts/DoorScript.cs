using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;

public class DoorScript : MonoBehaviour
{
    [SerializeField] private GameObject DoorMesh; //Door mesh to move

    private bool DoorOpen = false;
    private Vector3 DoorStartPosition;
    [SerializeField] private Vector3 DoorOpenPosition; //Global position to move the door mesh to when open

    [SerializeField] private int DoorSpeed = 15; //Speed that the door opens/closes

    enum DoorTypes // your custom enumeration
    {
        Proximity,
        Triggerable
    };

    [SerializeField] private DoorTypes DoorType;  // this public var should appear as a drop down

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DoorStartPosition = DoorMesh.transform.position;

        if (DoorType.ToString() == "Triggerable")
        {
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (DoorOpen)
        {
            if (DoorMesh.transform.position != DoorOpenPosition)
            {
                DoorMesh.transform.position = Vector3.MoveTowards(DoorMesh.transform.position, DoorOpenPosition, DoorSpeed * Time.deltaTime);
            }
        }
        else
        {
            if (DoorMesh.transform.position != DoorStartPosition)
            {
                DoorMesh.transform.position = Vector3.MoveTowards(DoorMesh.transform.position, DoorStartPosition, DoorSpeed * Time.deltaTime);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            DoorOpen = true;

            if(DoorType.ToString() == "Triggerable")
            {
                GetComponent<MeshRenderer>().enabled = false;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (DoorType.ToString() == "Proximity" && other.CompareTag("Player"))
        {
            DoorOpen = false;
        }
    }
}