using UnityEngine;
using System.Collections.Generic;
public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private List<ItemData> items = new List<ItemData>();

    public List<ItemData> Items => items;
}
