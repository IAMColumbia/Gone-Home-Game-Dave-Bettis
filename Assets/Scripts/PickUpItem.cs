using UnityEngine;

/// <summary>
/// Interactable objects that are "collected" by the player and added to their inventory.
/// </summary>


public class PickUpItem : Interactable
{
    [SerializeField] private ItemData itemData;
    [SerializeField] private AudioClip pickupSound;
    public void Setup()
    {
        displayText = "Pick up " + itemData.displayName;
        

    }

    protected override void DoInteract(PlayerInteractor playerInteractor)
    {
        base.DoInteract(playerInteractor);
        PlayerInventory inventory = playerInteractor.GetComponent<PlayerInventory>();
        inventory.Items.Add(this.itemData);
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, playerInteractor.transform.position);
        }
        Destroy(this.gameObject);
    }
}
