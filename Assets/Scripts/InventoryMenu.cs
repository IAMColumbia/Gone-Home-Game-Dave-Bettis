using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// UI menu that displays a list of PickUpItems the player has collected.
/// It also has a sectionto show an image of the selected item, and description,
/// fed from the pickup itme's item data.
/// </summary>
public class InventoryMenu : MonoBehaviour
{
    [Tooltip("The button player presses to toggle open / close the inventory menu.")]

    [SerializeField] private InputActionReference inventoryAction;

    [SerializeField] private PlayerInventory playerInventory;

    [SerializeField] private ItemSlot itemSlotPrefab;

    private CanvasGroup canvasGroup;
    private bool isOpen;

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        Close();
    }

    void OnEnable()
    {
        inventoryAction.action.performed += OnInventoryPerformed;
    }

    void OnDisable()
    {
        inventoryAction.action.performed -= OnInventoryPerformed;
    }

    private void RefreshInventorySlots()
    {
        foreach (ItemData itemData in playerInventory.Items)
        {

        }
    }


    private void OnInventoryPerformed(InputAction.CallbackContext callbackContext)
    {
        if (isOpen)
            Close();
        else
            Open();
    }

    /// <summary>
    /// Open the menu.
    /// </summary>
    private void Open()
    {
       canvasGroup.alpha = 1;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        isOpen = true;
    }

    /// <summary>
    /// Close the menu.
    /// </summary>
    private void Close()
    {
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        isOpen = false;
    }
}
