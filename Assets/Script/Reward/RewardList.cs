using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RewardList : MonoBehaviour
{
    [SerializeField]
    private ItemData pistolData;

    [SerializeField]
    private List<Reward> lowLevelRewards = new List<Reward>();

    [SerializeField]
    private List<Reward> middleLevelRewards = new List<Reward>();

    [SerializeField]
    private List<Reward> highLevelRewards = new List<Reward>();

    private void Awake()
    {
        SetRewardList();
    }

    private void SetRewardList()
    {
        SetLowLevelRewardList();
        SetMiddleLevelRewardList();
        SetHighLevelRewardList();
    }

    public void UpdateList()
    {
        GameManager.Instance.GetRewardManager().GetRewardList(lowLevelRewards, 0);
        GameManager.Instance.GetRewardManager().GetRewardList(middleLevelRewards, 1);
        GameManager.Instance.GetRewardManager().GetRewardList(highLevelRewards, 2);
    }


    private void SetLowLevelRewardList()
    {
        lowLevelRewards.Add(new Reward(RewardType.Status,"Move Faster",    "MoveSpeed + 10",          1, new RewardStatus(0,  0.1f, 0f, 0)));
        lowLevelRewards.Add(new Reward(RewardType.Status,"HP Plus",        "HP + 20",                 1, new RewardStatus(20, 0f,  0f, 0)));
        lowLevelRewards.Add(new Reward(RewardType.Status,"Defense Up",     "Player Defense + 5",      1, new RewardStatus(0,  0f,  0, 5)));
        lowLevelRewards.Add(new Reward(RewardType.Item, "Pistol",          "탄환을 직선으로 발사하는 무기", 1, pistolData));
    }

    private void SetMiddleLevelRewardList()
    {
        middleLevelRewards.Add(new Reward(RewardType.Status,"Move Faster+",   "MoveSpeed + 20",       2, new RewardStatus(0, 0.2f, 0f, 0)));
        middleLevelRewards.Add(new Reward(RewardType.Status,"HP Plus+",       "HP + 20",              2, new RewardStatus(20, 0, 0f, 0)));
        middleLevelRewards.Add(new Reward(RewardType.Status,"Defense Up+",    "Player Defense + 20",  2, new RewardStatus(0, 0, 0f, 20)));
    }

    private void SetHighLevelRewardList()
    {
        highLevelRewards.Add(new Reward(RewardType.Status,"HP Plus++",   "HP + 200", 3, new RewardStatus(200, 0, 0f, 0)));
        highLevelRewards.Add(new Reward(RewardType.Status,"금강불괴",     "입는 피해 10%감소", 3, new RewardStatus(0, 0, 10f, 0)));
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
