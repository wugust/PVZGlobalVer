using System.Collections;
using System.Collections.Generic;
using UnityEngine;




public class TravelZombie : Zombie
{
    


    
    public bool haveHand = true;
    public GameObject zombieHandPrefab;

    
    private new float atkTimer = 0;

    private new Plant currentEatPlant;

    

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
                MoveUpdate();
                break;
            case ZombieState.Eat:
                EatUpdate();
                break;
            case ZombieState.Die:
                break;
            default:
                break;
        }

    }

    void MoveUpdate()
    {
        rgd.MovePosition(rgd.position + Vector2.left * moveSpeed * Time.deltaTime);
    }
    //void MoveUpdate()
    //{
    //    // 1. 获取当前的动画移动速度
    //    float currentAnimSpeed = anim.speed;

    //    // 2. 获取移动权重
    //    float curveWeight = anim.GetFloat("MoveWeight");

    //    // 3. 核心公式：
    //    // 最终速度 = 步幅因子 * 动画移动速度 * 移动权重
    //    float finalSpeed = strideFactor * currentAnimSpeed * curveWeight;

    //    // 4. 应用移动
    //    rgd.MovePosition(rgd.position + Vector2.left * finalSpeed * Time.deltaTime);
    //}

    void EatUpdate()
    {
        atkTimer += Time.deltaTime;
        if (atkTimer > atkDuration && currentEatPlant != null)
        {
            currentEatPlant.TakeDamage(atkValue);
            atkTimer = 0;
        }
    }

    void DieUpdate()
    {

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Plant")
        {
            anim.SetBool("Attack", true);
            TransitionToEat();
            currentEatPlant = collision.GetComponent<Plant>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Plant")
        {
            anim.SetBool("Attack", false);
            zombieState = ZombieState.Move;
            currentEatPlant = null;
        }
    }

    

    public override void TakeDamage(int damage)
    {
        if (currentHP <= 0) return;
        this.currentHP -= damage;
        if (currentHP <= 0)
        {
            currentHP = -1;
            Dead();
        }

        float hpPercent = currentHP * 1f / HP;

        if (hpPercent <= .3f && haveHead)
        {
            haveHead = false;
            GameObject go = GameObject.Instantiate(zombieHeadPrefab, transform.position, Quaternion.identity);
            Destroy(go, 2);
            anim.SetTrigger("Head");
            atkValue = 0;
            DelayedDeadCoroutine(3);
        }

        if ((hpPercent <= .5f && haveHand))
        {
            GameObject go = GameObject.Instantiate(zombieHandPrefab, transform.position, Quaternion.identity);
            Destroy(go, 2);
            haveHand = false;
            Debug.Log("losehand");
            anim.SetTrigger("Hand");
        }

    }

    public override void Dead()
    {
        moveSpeed = 0;
        zombieState = ZombieState.Die;
        // 通知波次计数：不触发 OnDied 的话 aliveCount 不减，波次门控会卡住
        NotifyOnDied();
        anim.SetTrigger("Die");
        DestroyAfter();
    }

    public void DestroyAfter()
    {
        Destroy(gameObject, 2);
    }
}
