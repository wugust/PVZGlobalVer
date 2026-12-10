using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewZombieTest : Zombie
{
    // Start is called before the first frame update
    void Start()
    {
        rgd = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        currentHP = HP;
    }

    // Update is called once per frame
    void Update()
    {
        switch (zombieState)
        {
            case ZombieState.Move:
                
                break;
            case ZombieState.Eat:
                EatUpdate();
                break;
            case ZombieState.Die:
                break;
            default:
                break;
        }
        // 如果被风吹，优先处理风吹逻辑，覆盖原有状态机
        if (isBlownByStorm)
        {
            StormMoveUpdate();
            return;
        }

        switch (zombieState)
        {
            case ZombieState.Move:
                
                break;
                // ... 其他 case ...
        }
    }

    void EatUpdate()
    {
        atkTimer += Time.deltaTime;
        if (atkTimer > atkDuration && currentEatPlant != null)
        {
            currentEatPlant.TakeDamage(atkValue);
            atkTimer = 0;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {


        // 如果正在被风吹
        if (isBlownByStorm)
        {
            // 碰到防护林 -> 停下
            DfTree tree = collision.GetComponent<DfTree>();
            if (tree != null)
            {
                EndStormState();
                // 这里可以选择是否直接开始吃，或者退后一点点
                TransitionToEat();
                currentEatPlant = tree;
                anim.SetBool("isEating", true);
            }
            // 碰到其他植物 -> 忽略 (不执行任何逻辑，直接穿过)
            return;
        }



        if (collision.tag == "Plant")
        {
            anim.SetBool("isEating", true);
            TransitionToEat();
            currentEatPlant = collision.GetComponent<Plant>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Plant")
        {
            anim.SetBool("isEating", false);
            zombieState = ZombieState.Move;
            currentEatPlant = null;
        }
    }



}
