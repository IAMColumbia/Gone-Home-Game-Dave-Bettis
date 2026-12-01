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
    public DoorAnimationController linkedDoor;
    public virtual void Interact()
    {
        Debug.Log("You interacted with me!");
        DoorAnimationController door = linkedDoor != null ? linkedDoor : GetComponentInParent<DoorAnimationController>();

        if (door != null)
        {
            door.ToggleDoor();
        }
        else
        {
            Debug.LogWarning("Door controller not found!");
        }
    }

   
}
