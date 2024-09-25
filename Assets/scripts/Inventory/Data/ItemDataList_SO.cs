using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName ="ItemDataList_SO",menuName = "Inventory/ItemDataList_SO")]

public class ItemDataList_SO: ScriptableObject
{
    public List<ItemDetails> ItemDetailsLists;
    
    public ItemDetails GetItemDetails(ItemName itemName)
    {
        return ItemDetailsLists.Find(i =>i.itemName == itemName);
    }
}
[System.Serializable]
public class ItemDetails
{
    public ItemName itemName;

    public Sprite itemSprits;

    public string itemText;
}