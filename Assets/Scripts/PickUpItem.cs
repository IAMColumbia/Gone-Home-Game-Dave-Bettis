using UnityEngine;

/// <summary>
/// Interactable objects that are "collected" by the player and added to their inventory.
/// </summary>


public class PickUpItem : Interactable
{
    [SerializeField] private ItemData itemData;

     public void Setup()
    {
        DisplayText = "Pick up " + itemData.displayName;
        

    }

    protected override void DoInteract(PlayerInteractor playerInteractor)
    {
        base.DoInteract(playerInteractor);
        PlayerInventory inventory = playerInteractor.GetComponent<PlayerInventory>();
        inventory.Items.Add(this.itemData);
        Destroy(this.gameObject);
    }
}
