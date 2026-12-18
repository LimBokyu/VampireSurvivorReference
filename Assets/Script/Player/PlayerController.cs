using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.UI;

enum PlayerState { idle, daed }

public class PlayerController : MonoBehaviour
{

    [SerializeField]
    private float moveSpeed;

    [SerializeField]
    private Slider expUI;

    [SerializeField]
    private PoolManager pool;

    private CharacterController controller = null;
    private ItemManager itemManager = null;  

    private PlayerState state;
    private Vector3 mousePos;
    private Rigidbody rigid;
    private Animator anim;
    private bool banControl = false;

    private bool isDead = false;
    

    [SerializeField]
    private PlayerVital vital;

    [Space]
    [SerializeField] private int exp;
    [SerializeField] private int level;
    [SerializeField] private int maxEXP;
    [SerializeField] private int hp;
    [SerializeField] private float reduceDamage;
    [SerializeField] private int defense;

    private int maxhp;

    private void Awake()
    {
        state = PlayerState.idle;
        rigid = GetComponent<Rigidbody>();
        //anim = GetComponent<Animator>();
        anim = GetComponentInChildren<Animator>();
        controller = GetComponent<CharacterController>();
        itemManager = GetComponent<ItemManager>();
        vital = GetComponent<PlayerVital>();

        GameManager.Instance.SetPlayerController(this);
        GameManager.Instance.SetItemManager(itemManager);

        SetDefault();
    }

    private void SetDefault()
    {
        exp = 0;
        level = 1;
        maxEXP = 100;

        hp = 100;
        maxhp = 100;
        reduceDamage = 0;
        defense = 0;
        SetEXPUI();
        vital.ChangeHPValue();
    }

    private void SetEXPUI()
    {
        expUI.maxValue = maxEXP;
        expUI.value = exp;
    }

    public void EXPUp(int exp)
    {
       this.exp += exp;
        if(maxEXP <= this.exp)
        {
            int overEXP = this.exp - maxEXP;
            LevelUp(overEXP);
        }

        SetEXPUI();
    }

    private void LevelUp(int overEXP)
    {
        level++;
        maxEXP += (level * 20);
        exp = overEXP;
        GameManager.Instance.TimeControll(true);
        GameManager.Instance.ShowLevelUpReward();
    }

    public void PlayerGetDamaged(int damaged)
    {
        if (isDead)
            return;
        int finalDamage = (int)(Mathf.Max(0, damaged - defense) * (1f - reduceDamage / 100f));

        hp -= finalDamage;
        vital.ChangeHPValue();

        if (hp <= 0)
            PlayerDead();
    }


    private void Update()
    {
        if (banControl == true)
            return;

        switch (state)
        {
            case PlayerState.idle:
                PlayerMove();
                break;
            case PlayerState.daed:
                break;
        }

        GetMousePosition();
        LevelTest();
    }

    private void LevelTest()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            PlayerGetDamaged(50);
        }

        if(Input.GetKeyDown(KeyCode.O))
        {
            PlayerDead();
        }

        if(Input.GetKeyDown(KeyCode.P))
        {
            // 레벨업 테스트용
            EXPUp(maxEXP);
        }
    }

    private void PlayerMove()
    {
        float vAxis;
        float hAxis;

        vAxis = Input.GetAxisRaw("Vertical");
        hAxis = Input.GetAxisRaw("Horizontal");

        Vector3 moveVec = new Vector3(-hAxis, 0f,-vAxis).normalized;

        bool isMoving = moveVec.sqrMagnitude != 0f ? true : false;
        //Debug.Log(isMoving);
        anim.SetBool("isMoving", isMoving);
        //if(moveVec != Vector3.zero)
        //    transform.forward = Vector3.Lerp(transform.forward, moveVec, 0.5f);
        if (moveVec.sqrMagnitude > 0.001f)
        {
            transform.forward = moveVec;
        }
        //float maxSpeed = 10f;
        //if(rigid.velocity.magnitude > maxSpeed)
        //    rigid.velocity = rigid.velocity.normalized * maxSpeed;

        controller.Move(moveVec * moveSpeed * Time.deltaTime);
    }

    private void PlayerDead()
    {
        if (isDead)
            return;

        state = PlayerState.daed;
        isDead = true;

        GameManager.Instance.GameOver();
    }

    private void GetMousePosition()
    {
    }
    
    public void ControlRestored()
    {
        banControl = false;
    }

    public ItemManager GetItemManager()
    {
        return itemManager;
    }

    public void PlayerGetReward(RewardStatus status)
    {
        hp += status.GetHP();
        maxhp += status.GetHP();
        moveSpeed += status.GetMoveSpeed();
        defense += status.GetDefense();
        reduceDamage += status.GetReduceDamage();
        vital.ChangeHPValue();
    }

    public void PlayerGetSpecialReward()
    {
        int recoverHP = (int)(maxhp * 0.3f);
        hp += recoverHP;
        if (hp >= maxhp)
            hp = maxhp;

        vital.ChangeHPValue();
    }

    public int GetPlayerLevel()
    {
        return level;
    }

    public int GetPlayerMaxHP()
    {
        return maxhp;
    }

    public int GetPlayerHP()
    {
        return hp;
    }

    public PoolManager GetPoolManager()
    {
        return pool;
    }
}
