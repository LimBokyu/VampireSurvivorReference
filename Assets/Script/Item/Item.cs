using UnityEngine;

public class Item : MonoBehaviour
{
    protected int itemLevel = 0;
    private const int maxItemLevel = 5;

    [SerializeField]
    private ItemData itemData;

    private string itemName;

    private float attackInterval;

    private float attackTimer = 0f;

    private bool isAutoAttack = false;

    private ObjectPoolType poolType;

    private GameObject poolObject;
   

    private void Awake()
    {
        SettingItemData();
    }

    private void Update()
    {
        UpdateAutoAttack();
    }

    private void SettingItemData()
    {
        if (itemData == null)
            return;
        itemName = itemData.itemName;
        attackInterval = itemData.attackInterval;
        poolType = itemData.poolType;
    }

    //자동 공격 로직
    virtual public void UpdateAutoAttack()
    {
        //자동 공격이 활성화 된 상태가 아니라면 반환
        if (!isAutoAttack)
            return;

        //공격 타이머에 델타타임추가
        //공격 타이머가 공격 주기 보다 커 졌을 경우 공격 실행 및 공격 타이머 초기화
        attackTimer += Time.deltaTime;
        if(attackTimer >= attackInterval)
        {
            AutoAttack();
            attackTimer = 0f;
        }
    }

    //자식 클래스에서 구현할 자동 공격 메서드
    virtual public void AutoAttack()
    {

    }

    //자동 공격 시작
    virtual public void StartAutoAttack()
    {
        isAutoAttack = true;
        attackTimer = 0f;
    }

    virtual public void ChangeState()
    {

    }

    virtual public void GetPoolComponent()
    {

    }

    public ItemData GetItemData()
    {
        return itemData;
    }

    public bool isMaxLevel()
    {
        return itemLevel >= maxItemLevel;
    }

    public void SetPoolObject(GameObject pool)
    {
        poolObject = pool;
        GetPoolComponent();
    }

    //레벨 업
    public void LevelUp()
    {
        if(itemLevel < maxItemLevel)
        {
            itemLevel += 1;
            ChangeState();
            if(itemLevel == maxItemLevel)
            {
                //RewardManager에 자신을 제외하는 메서드 호출
            }
        }
    }

    public GameObject GetPoolObject()
    {
        return poolObject;
    }

    public string GetItemName()
    { return itemName; }

    public int GetItemLevel()
    { return itemLevel; }

    public ObjectPoolType GetObjectPoolType()
    { return poolType; }
}
