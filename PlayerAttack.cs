using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField]private float attackCooldown;
    [SerializeField]private Transform firePoint;
    [SerializeField]private GameObject[] fireballs;


    private Animator anim;
    private playermovment playermovment;
    private float cooldowntimer = Mathf.Infinity;
   private void Awake()
    {
        anim = GetComponent<Animator>();
        playermovment = GetComponent<playermovment>();
    }

   
    private void Update()
    {
        
        if (Input.GetMouseButtonDown(0) && cooldowntimer > attackCooldown && playermovment.canAttack())
        {
            Attack();


            cooldowntimer += Time.deltaTime;

        }
    }

    private void Attack()
    {
        anim.SetTrigger("attack");
        cooldowntimer = 0;


        //pool fireballs
        fireballs[FindFireball()].transform.position = firePoint.position;
        fireballs[FindFireball()].GetComponent<Projectile>().SetDirection(Mathf.Sign(transform.localScale.x));
    }
    private int FindFireball()
    {
        for (int i = 0; i < fireballs.Length; i++)
        {
            if (!fireballs[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
}
