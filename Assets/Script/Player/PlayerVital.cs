using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerVital : MonoBehaviour
{

    [SerializeField]
    private Slider hpBarSlider;

    private bool invincible = false;

    [SerializeField]
    private float invincibleTimer = 0.5f;

    private Vector3 offset = new Vector3(0f,0f,-1f);

    [SerializeField]
    private PlayerController playerController;

    private Coroutine InvincibilityCoroutine = null;

    private HitFlash flash;

    private void Awake()
    {
        flash = GetComponent<HitFlash>();
        playerController = GetComponent<PlayerController>();
    }

    private void LateUpdate()
    {
        FollowPlayer();
    }

    private void FollowPlayer()
    {
        //transform.position = Camera.main.WorldToScreenPoint(playerController.gameObject.transform.position - offset);
    }

    public void ChangeHPValue()
    {
        hpBarSlider.maxValue = playerController.GetPlayerMaxHP();
        hpBarSlider.value = playerController.GetPlayerHP();
    }

    private IEnumerator InvinsibleCoroutine()
    {
        yield return new WaitForSeconds(invincibleTimer);
        InvincibilityCoroutine = null;
        invincible = false;
    }


    private void OnTriggerStay(Collider other)
    {
        if (invincible == true)
            return;

        EnemyController ec = other.gameObject.GetComponentInParent<EnemyController>();
        if (ec != null)
        {
            invincible = true;
            flash.Flash();
            playerController.PlayerGetDamaged(ec.GetAttackDamage());
            //Debug.Log("Player Get Damaged!");
            if (InvincibilityCoroutine == null)
            {
                InvincibilityCoroutine = StartCoroutine(InvinsibleCoroutine());
            }
        }
    }
}
