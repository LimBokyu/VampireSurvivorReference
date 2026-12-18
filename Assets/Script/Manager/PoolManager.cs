using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ObjectPoolType { None, Bullet, Grenade, EXP }
public class PoolManager : MonoBehaviour
{
    [SerializeField]
    private GameObject bulletPool;

    [SerializeField]
    private GameObject grenadePool;

    [SerializeField]
    private GameObject EXPPool;

    public GameObject GetObjectPool(ObjectPoolType type)
    {
        switch (type)
        {
            case ObjectPoolType.Bullet:
                return bulletPool;
            case ObjectPoolType.Grenade:
                return grenadePool;
            case ObjectPoolType.EXP:
                return EXPPool;
            default:
                return null;
        }
    }
}
