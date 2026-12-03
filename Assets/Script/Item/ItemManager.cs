using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{

    private List<Item> itemList;
    private int listSize = 6;

    [SerializeField]
    private GameObject grenade;

    [SerializeField]
    private GameObject pistol;

    //테스트용 코드 나중에 삭제할것
    private Item item;
    private Item temp;

    //테스트용 코드 나중에 삭제할것
    private void Awake()
    {
        DefaultList();
        GameObject go = Instantiate(grenade,gameObject.transform);
        GameObject p = Instantiate(pistol, gameObject.transform);
        item = go.GetComponent<Item>();
        temp = p.GetComponent<Item>();
        LevelUpItem(item);
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.G))
        {
            LevelUpItem(item);
            //LevelUpItem(temp);
        }
    }

    private void DefaultList()
    {
        itemList = new List<Item>(listSize);
    }

    //아이템 레벨 업
    public void LevelUpItem(Item item)
    {
        //item이 null이면 종료
        if (item == null)
            return;

        //itemlist에서 item과 같은 Item을 찾아 ownedItem에 할당
        Item ownedItem = itemList.Find(n => n == item);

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
