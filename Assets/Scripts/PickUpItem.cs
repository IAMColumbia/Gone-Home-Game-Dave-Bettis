using UnityEngine;

/// <summary>
/// Interactable objects that are "collected" by the player and added to their inventory.
/// </summary>


public class PickUpItem : Interactable
{
    /// <summary>
    /// Text that is displayed in the inventory menu when you select this item.
    /// </summary>


    public string DescriptionText = "description text";

    protected override void DoInteract()
    {
        base.DoInteract();
        Destroy(this.gameObject);
    }
}
