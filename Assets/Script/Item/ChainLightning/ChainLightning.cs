using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChainLightning : Item
{
    private float chainRange;
    private int conductivity;
    private EnemyController[] visitedTargets;
    private Transform currentTarget;
    private int visitIndex = 0;

    [SerializeField]
    private GameObject lightningEffectPrefab;

    private EnemyController target = null;

    [SerializeField]
    private LayerMask enemyMask;

    private int damage;

    private Coroutine chainCoroutine = null;

    public override void AutoAttack()
    {
        if (chainCoroutine == null)
        {
            DefaultSetting();
            chainCoroutine = StartCoroutine(ChainAttack());
        }
    }

    public override void ChangeState()
    {
        switch (itemLevel)
        {
            case 1:
                damage = 15;
                conductivity = 2;
                chainRange = 5f;
                break;
            case 2:
                damage = 25;
                conductivity = 2;
                chainRange = 5f;
                break;
            case 3:
                damage = 40;
                conductivity = 3;
                chainRange = 7.5f;
                break;
            case 4:
                damage = 50;
                conductivity = 3;
                chainRange = 7.5f;
                break;
            case 5:
                damage = 70;
                conductivity = 5;
                chainRange = 10f;
                break;
            default:
                break;
        }

    }

    private void DefaultSetting()
    {
        visitedTargets = new EnemyController[conductivity];
        visitIndex = 0;
        target = null;
    }

    private IEnumerator ChainAttack()
    {
        currentTarget = gameObject.GetComponentInParent<PlayerController>().transform;
        for(int i =0; i<conductivity; i++)
        {
            if (CheckNearEnemy() == null)
            {
                chainCoroutine = null;
                yield break;
            }
            else
            {
                LightningAttack();
            }
            yield return new WaitForSeconds(0.1f);
        }
        chainCoroutine = null;
    }

    private EnemyController CheckNearEnemy()
    {
        Collider[] col = Physics.OverlapSphere(
            currentTarget.position,
            chainRange,
            enemyMask);

        if (col.Length == 0)
            return null;


        float nearDis = float.MaxValue;
        int nearNum = -1;
        for (int index = 0; index < col.Length; index++)
        {
            EnemyController enemy = col[index].GetComponentInParent<EnemyController>();
            if (enemy == null)
                continue;
            if (IsVisited(enemy))
                continue;
            float compareDis = Vector3.Distance(enemy.transform.position, currentTarget.position);
            if (nearDis > compareDis)
            {
                nearDis = compareDis;
                nearNum = index;
            }
            else
                continue;
        }
        if (nearNum == -1)
        {
            for (int index = 0; index < col.Length; index++)
            {
                EnemyController enemy = col[index].GetComponentInParent<EnemyController>();
                if (enemy == null)
                    continue;
                if (enemy.transform == currentTarget)
                    continue;
                float compareDis = Vector3.Distance(enemy.transform.position, currentTarget.position);
                if (nearDis > compareDis)
                {
                    nearDis = compareDis;
                    nearNum = index;
                }
                else
                    continue;
            }
            if (nearNum == -1)
                return null;
        }

        target = col[nearNum].GetComponentInParent<EnemyController>();
        return target;
    }

    private void LightningAttack()
    {
        if (target == null)
            return;

        Vector3 startPos = currentTarget.position;
        Vector3 endPos = target.transform.position;

        GameObject effect = Instantiate(lightningEffectPrefab);
        ChainLightningEffect lightning = effect.GetComponent<ChainLightningEffect>();
        lightning.Play(startPos, endPos);

        visitedTargets[visitIndex] = target;
        visitIndex++;
        currentTarget = target.transform;

        target.GetDamaged(damage);
    }

    private bool IsVisited(EnemyController enemy)
    {
        foreach(EnemyController e in visitedTargets)
        {
            if (e == enemy)
                return true;
        }

        return false;
    }
}
