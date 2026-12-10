using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class theTwo : Zombie
{

    public bool haveHand = true;
    public GameObject zombieHandPrefab;
    // 父类函数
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
            anim.SetBool("Eating", true);
            TransitionToEat();
            currentEatPlant = collision.GetComponent<Plant>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Plant")
        {
            anim.SetBool("Eating", false);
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
        if ((hpPercent <= .5f && haveHand))
        {
            GameObject go = GameObject.Instantiate(zombieHandPrefab, transform.position, Quaternion.identity);
            Destroy(go, 2);
            haveHand = false;
            Debug.Log("losehand");
            anim.SetTrigger("Hand");
        }

        if (hpPercent <= .3f && haveHead)
        {
            haveHead = false;
            GameObject go = GameObject.Instantiate(zombieHeadPrefab, transform.position, Quaternion.identity);
            Destroy(go, 2);
            anim.SetTrigger("Head");
            atkValue = 0;
        }

    }
    public void Touming()
    {
        anim.SetTrigger("Touming");
        SetCollidersEnabled(true); // 启用碰撞体
    }
    public void SetCollidersEnabled(bool enabled)//true为启用，false为禁用碰撞体
    {
        // 本体
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = enabled;

    }

    public void CloseBox()
    {
        SetCollidersEnabled(false);
    }

}
