using UnityEngine;

public class DoorLockInteract : MonoBehaviour
{
    [Header("Setting")]
    public bool disableAfterTrigger = true;

    [Header("References")]
    public GameObject doorObject;

    private void Start()
    {
        if (doorObject != null)
        {
            doorObject.SetActive(false);
        }
        else
        {
            Debug.LogError("Wall object not assigned in inspector!", this);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (doorObject != null)
            {
                doorObject.SetActive(true);
                Debug.Log("Wall appeared!");
            }
            if (disableAfterTrigger)
            {
                GetComponent<Collider>().enabled = false;
            }
        }
    }
}