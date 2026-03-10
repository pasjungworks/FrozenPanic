using UnityEngine;

public class InteractableBase : MonoBehaviour
{
    public string message;

    public virtual void Interact()
    {
        Debug.Log($"{name} : Interact");
    }
}
