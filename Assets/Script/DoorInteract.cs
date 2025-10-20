using UnityEngine;

public class DoorInteract : MonoBehaviour, IInteractable
{
    public Animator animator;
    private bool isOpen = false;

    public void Interact(EchoPlayerController player)
    {
        isOpen = !isOpen;
        if (animator != null)
            animator.SetBool("Open", isOpen);

        Debug.Log("Porte " + (isOpen ? "ouverte" : "fermée"));
    }
}
