using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections.Generic;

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
    [SerializeField] private GameObject endingPanel;
    [SerializeField] private ItemData finalMessage;
    private bool finalMessageRead = false;

    [SerializeField] private ItemSlot itemSlotPrefab;

    [SerializeField] private Transform ItemListPanel;
    [SerializeField] private Behaviour[] componentsToDisable;

    private CanvasGroup canvasGroup;
    private bool isOpen;
    private List<ItemSlot> itemSlots = new List<ItemSlot>();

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
        // destroy all the old inventory items slots.
        foreach (Transform child in ItemListPanel)
        {
            itemSlots.Clear();
            Destroy(child.gameObject);
        }
        // Generate new ones based on the current state of the inventory list.
        foreach (ItemData itemData in playerInventory.Items)
        {
            ItemSlot itemSlot = Instantiate(itemSlotPrefab, ItemListPanel);
            itemSlot.Setup(itemData, this);
            itemSlots.Add(itemSlot);
        }

        if (playerInventory.Items.Count > 0)
        {
         ShowItemDetails(playerInventory.Items[0]);
            itemSlots[0].SelcetItem();
        }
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
        Debug.Log("Selected: " + selectedItemData.displayName);

        SelectedItemImage.gameObject.SetActive(true);
        SelectedItemImage.sprite = selectedItemData.icon;
        SelectedItemDescriptionText.text = selectedItemData.description;
        if (finalMessage != null && selectedItemData == finalMessage)
        {
            finalMessageRead = true;
            
        }
    }

    private void ShowEmptyMenu()
    {
        SelectedItemImage.sprite = null;
        SelectedItemImage.gameObject.SetActive(false);
        SelectedItemDescriptionText.text = "Find an item and pick it up.";
    }

    public void DeselectAllItemSlots()
    {
        foreach (ItemSlot itemSlot in itemSlots)
        {
            itemSlot.DeselectItem();
        }
    }

    private void OnInventoryPerformed(InputAction.CallbackContext callbackContext)
    {
        if (endingPanel != null && endingPanel.activeSelf)
        {
            return;
        }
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
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        foreach (Behaviour component in componentsToDisable)
        {
            component.enabled = false;
        }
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
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (finalMessageRead && endingPanel != null)
        {
            endingPanel.SetActive(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

        }
        foreach (Behaviour component in componentsToDisable)
        {
            component.enabled = true;
        }
    }
}
