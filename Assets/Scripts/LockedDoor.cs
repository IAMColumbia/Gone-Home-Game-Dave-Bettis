using UnityEngine;


/// <summary>
/// Locked Doors begin locked. The player cannot interact with them to open the door unless they have 
/// a corresponding inventory item (the key).
/// The display text for the locked door should update based on whether the player has the key or not.
/// </summary>
public class LockedDoor : Door
{
    [Tooltip("The item must be in the player inventory to unlock the door.")]
    [SerializeField] private ItemData key;

    [Tooltip("This text is used while the door is locked.")]
    [SerializeField] private string LockedDisplayText;

    [Tooltip("If true, interacting with the door will remove the corresponding key from the player's inventory.")]
    [SerializeField] private bool consumesKey = false;

    protected override void Start()
    {
        base.Start();
        DisplayText = LockedDisplayText;
    }
}
