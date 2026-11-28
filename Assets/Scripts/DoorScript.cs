using System;
using UnityEngine;

public class DoorScript : MonoBehaviour
{
    [SerializeField] private GameObject DoorMesh; //Door mesh to move

    public int DoorOpen = 0;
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
    private void Start()
    {
        DoorStartPosition = DoorMesh.transform.position;
    }

    // Update is called once per frame
    private void Update()
    {
        if (DoorOpen > 0)
        {
            if (DoorMesh.transform.position != DoorStartPosition + DoorOpenPosition)
            {
                DoorMesh.transform.position = Vector3.MoveTowards(DoorMesh.transform.position, DoorStartPosition + DoorOpenPosition, DoorSpeed * Time.deltaTime);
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
        if (DoorType.ToString() == "Proximity")
        {
            Health health;

            if(other.CompareTag("Player"))
            {
                health = other.GetComponent<Health>();
            }
            else
            {
                health = other.transform.parent.GetComponent<Health>();
            }

            if(health != null)
            {
                DoorOpen++;
                health.doorTriggerCurrent = this;
                Debug.Log(DoorOpen.ToString());
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (DoorType.ToString() == "Proximity")
        {
            Health health;

            if(other.CompareTag("Player"))
            {
                health = other.GetComponent<Health>();
            }
            else
            {
                health = other.transform.parent.GetComponent<Health>();
            }

            if(health != null)
            {
                DoorOpen--;
                health.doorTriggerCurrent = null;
                Debug.Log(DoorOpen.ToString());
            }
        }
    }

    public void InteractFunction() //Called when interactable object is interacted with
    {
        DoorOpen++;
        gameObject.GetComponent<MeshRenderer>().enabled = false;
    }
}