using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EXPPool : MonoBehaviour
{
    [SerializeField]
    private GameObject EXP;

    private List<GameObject> expList = new List<GameObject>();

    private int listSize = 20;

    [SerializeField]
    private Transform poolParents;

    private void Awake()
    {
        SetList();
    }

    private void SetList()
    {
        for(int i=0; i<listSize; i++)
        {
            GameObject go = Instantiate(EXP, poolParents);
            expList.Add(go);
            go.SetActive(false);
        }
    }

    public GameObject GetEXPObject()
    {
        foreach(GameObject g in expList)
        {
            if(!g.activeInHierarchy)
            {
                g.SetActive(true);
                return g;
            }
        }

        GameObject go = Instantiate(EXP, poolParents);
        expList.Add(go);
        return go;
    }

    public void ReturnObject(GameObject go)
    {
        go.GetComponent<EXPObject>().StopAllCoroutines();
        go.SetActive(false);
    }
}
