using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Item : MonoBehaviour
{
    protected int itemLevel = 0;
    private int maxItemLevel = 5;

    [SerializeField]
    private float attackInterval = 2.0f;

    private float attackTimer = 0f;

    private bool isAutoAttack = false;
    
    [SerializeField]
    private string itemName;

    private void Update()
    {
        UpdateAutoAttack();
    }

    virtual public void UpdateAutoAttack()
    {
        if (!isAutoAttack)
            return;

        attackTimer += Time.deltaTime;
        if(attackTimer >= attackInterval)
        {
            AutoAttack();
            attackTimer = 0f;
        }
    }

    virtual public void AutoAttack()
    {

    }

    virtual public void StartAutoAttack()
    {
        isAutoAttack = true;
        attackTimer = 0f;
    }

    public void LevelUp()
    {
        if(itemLevel < maxItemLevel)
        {
            itemLevel += 1;
        }
    }

    public string GetItemName()
    { return itemName; }

    public int GetItemLevel()
    { return itemLevel; }
}
