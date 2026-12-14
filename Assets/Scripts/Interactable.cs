using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
/// <summary>
/// The player can interact with interactables by standing near them, 
/// looking at them, and then pressing the interact button.
/// </summary>

public class Interactable : MonoBehaviour
{
    

    [Tooltip("Text to display on the UI when the player looks at this object.")]
    [FormerlySerializedAs("DisplayText")]
    [SerializeField] protected string displayText = "Interactive Object";

    [SerializeField] private bool isReusable = true;


    /// <summary>
    /// Text to display on the UI when the player looks at this object.
    /// Subclasses can update this based on their state (like  a locked door).
    /// </summary>
    public virtual string GetDisplayText(PlayerInteractor playerInteractor)
    {
        return displayText;
    }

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
            if (this is LockedDoor lockedDoor && lockedDoor.isLocked)
            {
                return;
            }

            door.ToggleDoor();



        }
       
    }
    protected virtual void DoInteract(PlayerInteractor playerInteractor)
        {
            
        }
   

   
}
