using System.Collections.Generic;
using System.Text;
using UnityEngine;

public enum RewardPosition { left, middle, right }
public class RewardManager : MonoBehaviour
{
    [SerializeField]
    private RewardList rewardList;

    private ItemManager itemManager;

    [SerializeField]
    private List<Reward> lowLevelRewards;

    private List<Reward> availableLowRewards;

    [SerializeField]
    private List<Reward> middleLevelRewards;

    private List<Reward> availableMiddleRewards;

    [SerializeField]
    private List<Reward> highLevelRewards;

    private List<Reward> availableHighRewards;

    [SerializeField]
    private List<Reward> specialRewards;

    [SerializeField]
    private GameObject leftReward;

    [SerializeField]
    private GameObject middleReward;

    [SerializeField]
    private GameObject rightReward;

    private StringBuilder debug = new StringBuilder();

    private List<GameObject> rewardCards = new List<GameObject>();
    private List<Reward> rewards = new List<Reward>();

    private Reward left;
    private Reward middle;
    private Reward right;

    private RewardPosition rewardPosition;

    public void SetItemManager(ItemManager manager)
    {
        itemManager = manager;
    }

    public void RewardListSetting()
    {
        rewardCards.Clear();
        rewardCards.Add(leftReward);
        rewardCards.Add(middleReward);
        rewardCards.Add(rightReward);

        rewards.Clear();
    }

    public void SetRewardPosition(GameObject reward, RewardPosition position)
    {
        switch (position)
        {
            case RewardPosition.left:
                leftReward = reward;
                break;
            case RewardPosition.middle:
                middleReward = reward;
                break;
            case RewardPosition.right:
                rightReward = reward;
                break;
            default:
                break;
        }
    }

    public void GetRewardList(List<Reward> list, int grade)
    {
        switch(grade)
        {
            case 0:
                lowLevelRewards = list;
                break;
            case 1:
                middleLevelRewards = list;
                break;
            case 2:
                highLevelRewards = list;
                break;
            case 3:
                specialRewards = list;
                break;
            default:
                break;
        }
    }

    private int RandomGrade()
    {

        bool lowEmpty = availableLowRewards.Count == 0;
        bool middleEmpty = availableMiddleRewards.Count == 0;
        bool highEmpty = availableHighRewards.Count == 0;
        int low = 65;
        int middle = 30;
        int high = 5;

        int total = 0;
        total += !lowEmpty ? low : 0;
        total += !middleEmpty ? middle : 0;
        total += !highEmpty ? high : 0;

        if (total == 0)
            return -1;

        int random = Random.Range(0, total);

        int boundary = 0;

        if (!lowEmpty)
        {
            boundary += low;

            if (random < boundary)
                return 0;
        }

        if (!middleEmpty)
        {
            boundary += middle;

            if (random < boundary)
                return 1;
        }

        if (!highEmpty)
        {
            boundary += high;

            if (random < boundary)
                return 2;
        }

        return -1;
    }

    private void CheckItemReward(List<Reward> origin, List<Reward> available)
    {
        for(int i = 0; i < origin.Count; i++)
        {
            if(origin[i].GetRewardType() == RewardType.Item)
            {
                Item ownedItem = itemManager.FindOwnedItem(origin[i].GetItemData());
                if (ownedItem == null && !itemManager.HasEmptySlot())
                {
                    available.Remove(origin[i]);
                }
                else if (ownedItem != null && itemManager.IsItemMaxLevel(ownedItem))
                {

                    available.Remove(origin[i]);
                }
            }
        }
    }

    private void CheckOwnItems()
    {
        availableLowRewards = new List<Reward>(lowLevelRewards);
        availableMiddleRewards = new List<Reward>(middleLevelRewards);
        availableHighRewards = new List<Reward>(highLevelRewards);

        CheckItemReward(lowLevelRewards, availableLowRewards);
        CheckItemReward(middleLevelRewards, availableMiddleRewards);
        CheckItemReward(highLevelRewards, availableHighRewards);
    }

    private void SelectNormalRewards()
    {
        rewards.Clear();
        int totalCount = availableLowRewards.Count
                       + availableMiddleRewards.Count
                       + availableHighRewards.Count;

        if(totalCount >= 3)
        {
            while (rewards.Count < 3)
            {
                int grade = RandomGrade();
                List<Reward> list = new List<Reward>();
                switch (grade)
                {
                    case 0:
                        list = availableLowRewards;
                        break;
                    case 1:
                        list = availableMiddleRewards;
                        break;
                    case 2:
                        list = availableHighRewards;
                        break;
                    default:
                        break;
                }
                if (list.Count == 0)
                    continue;

                int random = Random.Range(0,list.Count);
                if (rewards.Find(n => n.GetTitle() == list[random].GetTitle()) == null)
                {
                    rewards.Add(list[random]);
                    list.Remove(list[random]);
                }
            }

        }
        else
        {
            for(int i = 0; i < availableLowRewards.Count; i++)
            {
                rewards.Add(availableLowRewards[i]);
            }
            for(int i = 0; i < availableMiddleRewards.Count; i++)
            {
                rewards.Add(availableMiddleRewards[i]);
            }
            for(int i = 0; i < availableHighRewards.Count; i++)
            {
                rewards.Add(availableHighRewards[i]);
            }

            while(rewards.Count < 3)
            {
                int random = Random.Range(0,specialRewards.Count);
                rewards.Add(specialRewards[random]);
            }
        }
    }

    

    public void ShowReward()
    {
        CheckOwnItems();
        SelectNormalRewards();

        for (int index=0; index < rewards.Count; index++)
        {
            rewardCards[index].GetComponent<RewardCard>().GetReward(rewards[index]);
        }
    }
}
