using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// UI menu that displays a list of PickUpItems the player has collected.
/// It also has a sectionto show an image of the selected item, and description,
/// fed from the pickup itme's item data.
/// </summary>
public class InventoryMenu : MonoBehaviour
{
    [Tooltip("The image that will be updated to show the selected item.")]
    [SerializeField] private Image SelectedItemImage;

    [Tooltip("The text that will be updated to show the selected item's info.")]
    [SerializeField] private TMP_Text SelectedItemDescriptionText;

    [Tooltip("The button player presses to toggle open / close the inventory menu.")]

    [SerializeField] private InputActionReference inventoryAction;

    [SerializeField] private PlayerInventory playerInventory;

    [SerializeField] private ItemSlot itemSlotPrefab;

    [SerializeField] private Transform ItemListPanel; 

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
        inventoryAction.action.Enable();
    }

    void OnDisable()
    {
        inventoryAction.action.performed -= OnInventoryPerformed;
    }

    private void RefreshInventorySlots()
    {
        // destroy all the old inventory items buttons.
        foreach (Transform child in ItemListPanel)
        {
            Destroy(child.gameObject);
        }
        // Generate new ones based on the current state of the inventory list.
        foreach (ItemData itemData in playerInventory.Items)
        {
            ItemSlot itemSlot = Instantiate(itemSlotPrefab, ItemListPanel);
            itemSlot.Setup(itemData, this);
        }

        if (playerInventory.Items.Count > 0)
        ShowItemDetails(playerInventory.Items[0]);
        else
        ShowEmptyMenu();


    }

    /// <summary>
    /// When player clicks an in the inventory menu, populate these UI
    /// fields with the item's data (image and description text).
    /// </summary>
    /// <param name="selectedItemData"></param>
    public void ShowItemDetails(ItemData selectedItemData)
    {
        SelectedItemImage.gameObject.SetActive(true);
        SelectedItemImage.sprite = selectedItemData.icon;
        SelectedItemDescriptionText.text = selectedItemData.description;
    }

    private void ShowEmptyMenu()
    {
        SelectedItemImage.sprite = null;
        SelectedItemImage.gameObject.SetActive(false);
        SelectedItemDescriptionText.text = "Find an item and pick it up.";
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
        RefreshInventorySlots();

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
