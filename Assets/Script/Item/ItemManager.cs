using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{

    private List<Item> itemList;
    private int listSize = 6;

    private void Awake()
    {
        DefaultList();
    }

    private void DefaultList()
    {
        itemList = new List<Item>(listSize);
    }

    public void LevelUpItem(Item item)
    {
        if (item == null)
            return;

        Item ownedItem = itemList.Find(n => n == item);

        if(ownedItem == null)
        {
            AddItemList(item);
        }
        else
        {
            UpdateItemLevel(ownedItem);
        }
    }

    private void AddItemList(Item item)
    {
        itemList.Add(item);
        item.LevelUp();
        item.StartAutoAttack();
    }

    private void UpdateItemLevel(Item item)
    {
        item.LevelUp();
    }
}
