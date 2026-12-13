using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    [SerializeField] Button button;
     


    public void Setup(ItemData itemData, InventoryMenu inventoryMenu)
    {
        label.text = itemData.displayName;
        button.onClick.AddListener(() => inventoryMenu.ShowItemDetails(itemData));
    }
}
