using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    [SerializeField] Button button;
     


    public void Setup(ItemData itemData)
    {
        label.text = itemData.displayName;
    }
}
