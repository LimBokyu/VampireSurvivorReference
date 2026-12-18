using System.Collections;
using System.Collections.Generic;
using UnityEngine;

enum expState { drop, get }
public class EXPObject : MonoBehaviour
{
    private expState state;

    [SerializeField]
    private LayerMask playerMask;

    private float checkRadius = 3.5f;

    private int expPoint = 10;

    private PlayerController player = null;

    private Coroutine dropEXP = null;

    private YieldInstruction destroyTimer = new WaitForSeconds(5f);

    private Vector3 firstPosition;

    private EXPPool pool;

    private float lerp = 0f;


    private void OnEnable()
    {
        SetDefault();
    }

    private void SetDefault()
    {
        dropEXP = StartCoroutine(DropEXP());
        state = expState.drop;
        player = null;
        lerp = 0f;
    }

    private void Update()
    {
        switch (state)
        {
            case expState.drop:
                CheckPlayer();
                break;
            case expState.get:
                PlayerGetEXP();
                break;
        }
    }

    private void CheckPlayer()
    {
        Collider[] col = Physics.OverlapSphere(transform.position, checkRadius, playerMask);

        if (col.Length == 0)
            return;
        else
        {
            player = col[0].gameObject.GetComponentInParent<PlayerController>();
            state = expState.get;
            StopCoroutine(dropEXP);
            dropEXP = null;
        }
    }

    private void PlayerGetEXP()
    {
        lerp = Mathf.Clamp01(lerp + (2 * Time.deltaTime));
        transform.position = Vector3.Lerp(firstPosition, player.gameObject.transform.position, lerp);
    }

    private IEnumerator DropEXP()
    {
        yield return destroyTimer;
        pool.ReturnObject(gameObject);
        //Destroy(gameObject);
    }

    public void SetFirstPosition(Vector3 pos)
    {
        firstPosition = pos;
    }

    public void SetPool(EXPPool pool)
    {
        this.pool = pool;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            other.gameObject.GetComponentInParent<PlayerController>().EXPUp(expPoint);

            pool.ReturnObject(gameObject);
            //Destroy(gameObject, 0.1f);
        }
    }
}
