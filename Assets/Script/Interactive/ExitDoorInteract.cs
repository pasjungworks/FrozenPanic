using UnityEngine;

public class ExitDoorInteract : InteractableBase
{
    public Animator doorAnim;
    public bool isOpen;

    public override void Interact()
    {   
        base.Interact();

        if (KeycardInteract.hasKeycard)
        {
            isOpen = !isOpen;
            doorAnim.SetBool("isOpen", isOpen);
        }
        else
        {
            Debug.Log("need keycard");
        }

    }
}
