using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GrenadeProjectile : MonoBehaviour
{
    enum GrenadeState { move, explosion }

    private GrenadeState state;

    [SerializeField]
    private int damage;

    [SerializeField]
    private GameObject explosion;

    [SerializeField]
    private float flyingDistance;

    private float moveDistance = 0f;

    [SerializeField]
    private float moveSpeed = 0.7f;

    [SerializeField]
    private LayerMask enemyLayer;

    [SerializeField]
    private float explosionRange;

    private GrenadePool pool;

    private void OnEnable()
    {
        SetDefault(); 
    }

    private void SetDefault()
    {
        moveDistance = 0f;
        state = GrenadeState.move;
    }

    private void Update()
    {
        switch (state)
        { 
            case GrenadeState.move:
                MovingGrenade();
                break;
            case GrenadeState.explosion:
                break;
        }
    }

    public void SetObjectPool(GrenadePool pool)
    {
        this.pool = pool;
    }

    private void MovingGrenade()
    {
        //설정한 flyingDistance 만큼 이동
        float deltaDistance = 0f;
        deltaDistance += moveSpeed * Time.deltaTime;
        moveDistance += deltaDistance;
        transform.position += transform.forward * deltaDistance;

        //설정한 flyingDistance 만큼 이동시 state를 Explosion으로 변경하고 폭발 함수를 실행
        if(flyingDistance <= moveDistance)
        {
            state = GrenadeState.explosion;
            Explosion();
        }
    }

    private void Explosion()
    {
        //범위 내의 enemyLayer를 가진 Collider를 체크
        Collider[] col = 
            Physics.OverlapSphere(
                transform.position, 
                explosionRange, 
                enemyLayer);

        //체크된 Collider를 가지고 있는 enemy에게 데미지를 입힘
        foreach(Collider c in col)
        {
            EnemyController enemy = c.GetComponentInParent<EnemyController>();
            if(enemy != null)
            {
                enemy.GetDamaged(damage);
            }
        }

        GameObject go = pool.GetPoolObject(ObjectType.Particle);
        go.transform.position = transform.position;
        Explosion e = go.GetComponent<Explosion>();
        e.SetObjectPool(pool);
        e.StartParticle();
        //이 오브젝트를 파괴 <- 이후 오브젝트 풀로 변경할 예정 <임시 구현>
        pool.ReturnObject(gameObject);
    }

    //itemLevel에 따른 데미지 변경
    public void GetItemLevel(int itemLevel)
    {
        switch (itemLevel)
        {
            case 1:
            case 2:
                damage = 20;
                break;
            case 3:
            case 4:
                damage = 35;
                break;
            case 5:
                damage = 50;
                break;
            default:
                break;
        }

    }
    
    //테스트용
    //private void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.red;
    //    Gizmos.DrawWireSphere(transform.position, explosionRange);
    //}
}
