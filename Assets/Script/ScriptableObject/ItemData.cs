using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/ItemData")]
public class ItemData : ScriptableObject
{
    public string itemID;

    public string description;

    public GameObject itemPrefab;

    public string itemName;

    public Sprite icon;

    public float attackInterval;

    public ObjectPoolType poolType;
}
