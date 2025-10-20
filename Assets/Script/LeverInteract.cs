using UnityEngine;

public class LeverInteract : MonoBehaviour, IInteractable
{
    public Animator animator;
    public bool toggleable = true; // peut être actionné plusieurs fois ?
    private bool isActive = false;

    public void Interact(EchoPlayerController player)
    {
        if (!toggleable && isActive) return;

        isActive = !isActive;
        if (animator != null)
            animator.SetTrigger("Toggle");

        Debug.Log("Levier activé !");
    }
}
