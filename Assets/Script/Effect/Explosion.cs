using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    private ParticleSystem particle;

    private GrenadePool pool;

    public void Update()
    {
        if(!particle.IsAlive())
        {
            pool.ReturnObject(gameObject);
        }
    }

    public void SetObjectPool(GrenadePool pool)
    {
        this.pool = pool;
    }
}
