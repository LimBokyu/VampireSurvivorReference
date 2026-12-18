using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ItemManager : MonoBehaviour
{

    private List<Item> itemList;
    private int listSize = 6;
    private const int maxItemLevel = 5;

    [SerializeField]
    private GameObject startWeapon;

    [SerializeField]
    private PlayerController player;

    private void Awake()
    {
        DefaultList();
        GetItem(startWeapon);
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.G))
        {
            //LevelUpItem(item);
            //LevelUpItem(temp);
        }
    }

    private void DefaultList()
    {
        itemList = new List<Item>(listSize);
    }

    public void GetItem(GameObject itemGO)
    {
        Item item = itemGO.GetComponent<Item>();
        Item ownedItem = FindItem(item);
        if (ownedItem == null)
        {
            if (itemList.Count == listSize)
                return;
            GameObject go = Instantiate(itemGO, gameObject.transform);
            Item levelUpItem = go.GetComponent<Item>();
            ObjectPoolSetting(levelUpItem);
            LevelUpItem(levelUpItem);
        }
        else
        {
            LevelUpItem(ownedItem);
        }
    }

    public Item FindItem(Item item)
    {
        if (item == null)
            return null;
        if (item.GetItemData() == null)
            return null;

        Item searchItem = itemList.Find(n => n.GetItemData().itemID == item.GetItemData().itemID);

        return searchItem;
    }

    public Item FindOwnedItem(ItemData id)
    {
        if (id == null)
            return null;
        Item item = itemList.Find(n => n.GetItemData().itemID == id.itemID);
        return item;
    }

    public int GetItemLevel(Item item)
    {
        Item searchItem = FindItem(item);
        if (searchItem == null)
            return -1;

        return searchItem.GetItemLevel();
    }

    public int GetMaxLevelItemCount()
    {
        int count = 0;
        for(int i = 0; i < itemList.Count; i++)
        {
            if (itemList[i].GetItemLevel() == maxItemLevel)
                count++;
        }
        return count;
    }

    public List<Item> GetAvailableItems()
    {
        List<Item> items = new List<Item>();

        for(int i = 0; i < itemList.Count; i++)
        {
            if (itemList[i].GetItemLevel() != maxItemLevel)
            {
                items.Add(itemList[i]);
            }
        }

        return items;
    }

    public bool IsAllMaxLevel()
    {
        int maxLevelItemCount = 0;
        for(int i = 0; i < itemList.Count; i++)
        {
            if (itemList[i].GetItemLevel() == maxItemLevel)
                maxLevelItemCount++;
        }

        return itemList.Count    == listSize
            && maxLevelItemCount == listSize;
    }

    public bool IsItemMaxLevel(Item item)
    {
        return maxItemLevel == GetItemLevel(item);
    }

    public bool HasEmptySlot()
    {
        return itemList.Count < listSize;
    }

    private void ObjectPoolSetting(Item item)
    {
        if(item.GetItemData().poolType != ObjectPoolType.None)
        {
            PoolManager pool = player.GetPoolManager();
            GameObject poolObject = pool.GetObjectPool(item.GetItemData().poolType);
            item.SetPoolObject(poolObject);
        }
    }

    //아이템 레벨 업
    public void LevelUpItem(Item item)
    {
        //item이 null이면 종료
        if (item == null)
            return;

        //itemlist에서 item과 같은 Item을 찾아 ownedItem에 할당
        Item ownedItem = FindItem(item);

        //가지고있지 않았다면 AddItemList 가지고 있었다면 UpdateItemLevel을 실행
        if(ownedItem == null)
        {
            AddItemList(item);
        }
        else
        {
            UpdateItemLevel(ownedItem);
        }
    }

    //아이템 최초 습득시의 함수
    //아이템을 리스트에 추가
    //아이템을 레벨 업
    //아이템의 자동 공격을 시작
    private void AddItemList(Item item)
    {
        itemList.Add(item);
        item.LevelUp();
        item.StartAutoAttack();
    }

    //아이템을 이미 보유 시의 함수
    //아이템의 레벨 업
    private void UpdateItemLevel(Item item)
    {
        item.LevelUp();
    }
}
