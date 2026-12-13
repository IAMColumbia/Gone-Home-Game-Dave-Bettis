using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    [SerializeField] Button button;
    [SerializeField] GameObject selectedIndicatorPanel;


    public void Setup(ItemData itemData, InventoryMenu inventoryMenu)
    {
        label.text = itemData.displayName;
        button.onClick.AddListener(() => inventoryMenu.ShowItemDetails(itemData));
        button.onClick.AddListener(() => inventoryMenu.DeselectAllItemSlots());
        button.onClick.AddListener(() => SelcetItem());
    }

    public void SelcetItem()
    {
        selectedIndicatorPanel.SetActive(true);
    }

    public void DeselectItem()
    {
        selectedIndicatorPanel.SetActive(false);
    }
}
