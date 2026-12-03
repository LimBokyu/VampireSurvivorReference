using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAutoAttack : Item
{
    private bool inRange = false;
    private float shootRange = 5f;

    private int damage;
    private int pierce;

    [SerializeField]
    private LayerMask enemyMask;

    private Vector3 shootDir = Vector3.zero;
    private float verDir = 0f;

    [SerializeField]
    private BulletPool pool;

    public override void AutoAttack()
    {
        CheckEnemy();
        AutoFire();
    }

    public override void ChangeState()
    {
        switch (itemLevel)
        {
            case 1:
                pierce = 1;
                damage = 10;
                break;
            case 2:
                pierce = 2;
                damage = 20;
                break;
            case 3:
                pierce = 3;
                damage = 30;
                break;
            case 4:
                pierce = 4;
                damage = 40;
                break;
            case 5:
                pierce = 999;
                damage = 50;
                break;
            default:
                break;
        }
    }

    //적이 공격 범위 내로 들어왔는지 확인하여 기본공격의 방향을 설정하는 함수
    private void CheckEnemy()
    {
        //shootRange를 반경으로 삼는 원에 enemyMask를 가진 Collider가 있다면 col 배열에 추가
        Collider[] col = Physics.OverlapSphere(transform.position, shootRange, enemyMask);

        if (col.Length == 0)
        {
            shootDir = Vector3.zero;
            inRange = false;
            return;
        }
        else
        {
            float nearDis = Vector3.Distance(col[0].transform.position, transform.position);
            int nearNum = 0;
            for(int index=1; index<col.Length; index++)
            {
                float compareDis = Vector3.Distance(col[index].transform.position, transform.position);
                if (nearDis > compareDis)
                {
                    nearDis = compareDis;
                    nearNum = index;
                }
                else
                    continue;
            }

            inRange = true;

            Vector3 vec = (col[nearNum].transform.position - transform.position);
            shootDir = new Vector3(vec.x, verDir, vec.z).normalized;
        }
    }

    private void AutoFire()
    {
        if(!inRange)
        {
            shootDir = transform.forward;
            Shoot();
        }
        else if(inRange)
        {
            Shoot();
        }
    }

    //발사 로직이 들어있는 함수
    private void Shoot()
    {
        //오브젝트 풀에서 오브젝트를 가져오고 Bullet 컴포넌트를 저장
        GameObject go = pool.GetPoolObject();
        Bullet bc = go.GetComponent<Bullet>();

        //가져온 오브젝트를 Player위치로 이동시키고 방향과 관통력 데미지 설정후 쿨타임ON
        go.transform.position = gameObject.transform.position;
        bc.SetDirection(shootDir);
        bc.Initialize(pierce, damage);
    }

}
