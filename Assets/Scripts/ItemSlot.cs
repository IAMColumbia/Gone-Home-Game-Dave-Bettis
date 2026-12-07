using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    [SerializeField] Button button;
    [SerializeField] ItemData itemData;
     void Start()
    {
        label.text = itemData.displayName;
    }
}
