using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardStatus
{ 
    private int hp;
    private float moveSpeed;
    private float reduceDamage;
    private int defense;

    public RewardStatus(int hp, float moveSpeed, float reduceDamage, int defense)
    {
        this.hp = hp;
        this.moveSpeed = moveSpeed;
        this.reduceDamage = reduceDamage;
        this.defense = defense;
    }

    public int GetHP()
    {
        return hp;
    }

    public float GetMoveSpeed()
    {
        return moveSpeed;
    }

    public float GetReduceDamage()
    {
        return reduceDamage;
    }

    public int GetDefense()
    {
        return defense;
    }
}
