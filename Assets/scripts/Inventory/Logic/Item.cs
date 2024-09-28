using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public ItemName itemName;

    public virtual void ClickItem()
    {
        InventoryManager.Instance.AddItemName(itemName);
        this.gameObject.SetActive(false);
    }
}
