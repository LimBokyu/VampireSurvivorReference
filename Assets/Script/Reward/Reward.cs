using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public enum RewardType { Status, Item, Special }
public class Reward
{
    private string title;
    private string rewardText;
    private int grade;

    private RewardType type;

    private RewardStatus status;

    private ItemData itemData;

    public Reward(RewardType type, string name, string rewardText, int grade, RewardStatus status)
    {
        this.type = type;
        this.title = name; 
        this.rewardText = rewardText; 
        this.grade = grade;
        this.status = status;
    }

    public Reward(RewardType type, string name, string rewardText, int grade, ItemData itemData)
    {
        this.type = type;
        this.title = name;
        this.rewardText = rewardText;
        this.grade = grade;
        this.itemData = itemData;
    }

    public string GetTitle()
    {
        return title;
    }

    public string GetRewardText()
    {
        return rewardText;
    }

    public int GetGrade()
    {
        return grade;
    }

    public RewardStatus GetStatus()
    {
        return status;
    }

    public ItemData GetItemData()
    {
        return itemData;
    }

    public RewardType GetRewardType()
    {
        return type;
    }
}
