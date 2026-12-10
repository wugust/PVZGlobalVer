using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MuddyZom : Zombie
{
    // Zombie代码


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
            zombieState = ZombieState.Eat;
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

        if (hpPercent <= .3f )
        {
            haveHead = false;
            
            
            anim.SetTrigger("break");
            Debug.Log("Break");
        }

    }
    // 子类MuddyZom独有代码

    public override void Dizzy(float duration)
    {
        // 如果希望保留基类行为可以调用 base.Dizzy(duration);
        // base.Dizzy(duration);

        // 使用子类自定义协程实现
        StartCoroutine(DizzyCoroutine(duration));
        Debug.Log("Muddy");
    }

    private IEnumerator DizzyCoroutine(float duration)
    {
        float originalSpeed = moveSpeed;
        int originAtk = atkValue;
        GameObject dizzyEffect = null;

        moveSpeed = 0;
        if (anim != null)
        {
            anim.speed = 0; // 停止动画播放
            atkValue = 0;
            // 在Dizzy位置生成DizzyPrefab
            if (DizzyPrefab != null)
            {
                dizzyEffect = Instantiate(DizzyPrefab, DizzyTrans.position, Quaternion.identity, DizzyTrans);
            }
        }

        yield return new WaitForSeconds(duration);

        moveSpeed = originalSpeed;
        if (anim != null)
        {
            anim.speed = 1; // 恢复动画播放
            atkValue = originAtk;
            // 销毁眩晕特效
            if (dizzyEffect != null)
            {
                Destroy(dizzyEffect);
            }
        }
    }




}
