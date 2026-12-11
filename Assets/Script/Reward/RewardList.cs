using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RewardList : MonoBehaviour
{
    [SerializeField]
    private ItemData pistolData;
    [SerializeField]
    private ItemData grenadeData;
    [SerializeField]
    private ItemData chainLightningData;

    [SerializeField]
    private List<Reward> lowLevelRewards = new List<Reward>();

    [SerializeField]
    private List<Reward> middleLevelRewards = new List<Reward>();

    [SerializeField]
    private List<Reward> highLevelRewards = new List<Reward>();

    private List<Reward> specialRewards = new List<Reward>();

    private void Awake()
    {
        SetRewardList();
    }

    private void SetRewardList()
    {
        SetLowLevelRewardList();
        SetMiddleLevelRewardList();
        SetHighLevelRewardList();
        SetSpecialRewardList();
    }

    public void UpdateList()
    {
        GameManager.Instance.GetRewardManager().GetRewardList(lowLevelRewards,    0);
        GameManager.Instance.GetRewardManager().GetRewardList(middleLevelRewards, 1);
        GameManager.Instance.GetRewardManager().GetRewardList(highLevelRewards,   2);
        GameManager.Instance.GetRewardManager().GetRewardList(specialRewards,     3);
    }


    private void SetLowLevelRewardList()
    {
        //lowLevelRewards.Add(new Reward(RewardType.Status,"Move Faster",    "MoveSpeed + 10",          1, new RewardStatus(0,  0.1f, 0f, 0)));
        //lowLevelRewards.Add(new Reward(RewardType.Status,"HP Plus",        "HP + 20",                 1, new RewardStatus(20, 0f,  0f, 0)));
        //lowLevelRewards.Add(new Reward(RewardType.Status,"Defense Up",     "Player Defense + 5",      1, new RewardStatus(0,  0f,  0, 5)));
        lowLevelRewards.Add(new Reward(RewardType.Item, "Pistol",          "탄환을 직선으로 발사하는 무기", 1, pistolData));
    }

    private void SetMiddleLevelRewardList()
    {
        middleLevelRewards.Add(new Reward(RewardType.Status,"Move Faster+",   "MoveSpeed + 20",       2, new RewardStatus(0, 0.2f, 0f, 0)));
        //middleLevelRewards.Add(new Reward(RewardType.Status,"HP Plus+",       "HP + 20",              2, new RewardStatus(20, 0, 0f, 0)));
        //middleLevelRewards.Add(new Reward(RewardType.Status,"Defense Up+",    "Player Defense + 20",  2, new RewardStatus(0, 0, 0f, 20)));
        middleLevelRewards.Add(new Reward(RewardType.Item, "Grenade", "일정 거리를 날아가고 원형 피해를 주는 무기", 2, grenadeData));
    }

    private void SetHighLevelRewardList()
    {
        //highLevelRewards.Add(new Reward(RewardType.Status,"HP Plus++",   "HP + 200", 3, new RewardStatus(200, 0, 0f, 0)));
        //highLevelRewards.Add(new Reward(RewardType.Status,"금강불괴",     "입는 피해 10%감소", 3, new RewardStatus(0, 0, 10f, 0)));
        highLevelRewards.Add(new Reward(RewardType.Item, "ChainLightning", "적을 타고다니며 연속 피해를 주는 무기", 3, chainLightningData));
    }

    private void SetSpecialRewardList()
    {
        specialRewards.Add(new Reward(RewardType.Status, "체력 회복", "", 1, new RewardStatus(0, 0, 0, 0)));
        specialRewards.Add(new Reward(RewardType.Status, "회복력 증가", "", 1, new RewardStatus(0, 0, 0, 0)));
        specialRewards.Add(new Reward(RewardType.Status, "특별 보상", "", 1, new RewardStatus(0, 0, 0, 0)));
    }

    public List<Reward> GetRewardCardList(int grade)
    {
        switch(grade)
        {
            case 0:
                return lowLevelRewards;
            case 1:
                return middleLevelRewards;
            case 2:
                return highLevelRewards;
            default:
                return null;
        }
    }
}
