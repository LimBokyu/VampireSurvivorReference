using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ObjectType { Grenade, Particle }

public class GrenadePool : MonoBehaviour
{

    [SerializeField]
    private GameObject grenade;

    [SerializeField]
    private GameObject explosionParticle;

    private List<GameObject> particleList = new List<GameObject>();
    private List<GameObject> grenadeList = new List<GameObject>();

    [SerializeField]
    private Transform poolParents;

    private int listSize = 8;

    private void Awake()
    {
        SettingPool();
    }

    private void SettingPool()
    {
        for(int i = 0; i < listSize; i++)
        {
            GameObject g = Instantiate(grenade,poolParents);
            GameObject p = Instantiate(explosionParticle, poolParents);
            g.GetComponent<GrenadeProjectile>().SetObjectPool(this);
            grenadeList.Add(g);
            g.SetActive(false);
            particleList.Add(p);
            p.SetActive(false);
        }
    }

    public GameObject GetPoolObject(ObjectType type)
    {
        switch (type)
        {
            case ObjectType.Grenade:
                foreach (GameObject grenade in grenadeList)
                {
                    if (!grenade.activeInHierarchy)
                    {
                        grenade.SetActive(true);
                        return grenade;
                    }
                }

                GameObject g = Instantiate(grenade, poolParents);
                g.GetComponent<GrenadeProjectile>().SetObjectPool(this);
                grenadeList.Add(g);
                return g;
            case ObjectType.Particle:
                foreach (GameObject particle in particleList)
                {
                    if (!particle.activeInHierarchy)
                    {
                        particle.SetActive(true);
                        return particle;
                    }
                }

                GameObject p = Instantiate(explosionParticle, poolParents);
                particleList.Add(p);
                return p;
            default:
                return null;
        }

    }

    public void ReturnObject(GameObject go)
    {
        go.SetActive(false);
    }
}
