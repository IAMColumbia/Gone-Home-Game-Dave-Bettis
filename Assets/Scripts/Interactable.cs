using Unity.VisualScripting;
using UnityEngine;
/// <summary>
/// The player can interact with interactables by standing near them, 
/// looking at them, and then pressing the interact button.
/// </summary>

public class Interactable : MonoBehaviour
{
    /// <summary>
    /// Text to display on the UI when the player looks at this object.
    /// </summary>


    public string DisplayText = "Interactive Object";

    [SerializeField] private bool isReusable = true;

    public bool CanInteractWith => isReusable || !hasBeenUsed;

    public bool hasBeenUsed;

    public DoorAnimationController linkedDoor;
    public void Interact(PlayerInteractor playerInteractor)
    {
        Debug.Log("You interacted with me!");
        DoorAnimationController door = linkedDoor != null ? linkedDoor : GetComponentInParent<DoorAnimationController>();

        if (hasBeenUsed && !isReusable)
        {
            
            return;
        }

        Debug.Log($"Interacted with {name}");
        hasBeenUsed = true;
        DoInteract(playerInteractor);

        if (door != null)
        {
            door.ToggleDoor();
        }
       
    }
    protected virtual void DoInteract(PlayerInteractor playerInteractor)
        {
            
        }
   

   
}
