using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DavidZombie : Zombie
{
    public bool haveHand = true;
    public GameObject zombieHandPrefab;
    public bool Iron = false;
    public bool isRunning = false;
    public bool First = true;
    private bool firstKillDone = false;  // 是否已完成首次秒杀



    void Awake()
    {
        rgd = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        currentHP = HP;
    }


    // Start is called before the first frame update
    void Start()
    {
        Run();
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

        // 被钢铁后罚站：不移动
        if (Iron) return;

        rgd.MovePosition(rgd.position + Vector2.left * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Plant")
        {
            StopRun();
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
            currentHP = Mathf.Min(currentHP + 200, HP);     // 回血200（不超过满血）
            anim.SetBool("Attack", false);
            zombieState = ZombieState.Move;
            currentEatPlant = null;
        }
    }

    void EatUpdate()
    {
        if (Iron) return;  // 被钢铁后丧失攻击能力

        atkTimer += Time.deltaTime;
        if (atkTimer > atkDuration && currentEatPlant != null)
        {
            AudioManager.Instance.PlayClip(Config.chomp);

            if (!firstKillDone)
            {
                // 首次吃植物：秒杀 + 停止跑步
                currentEatPlant.TakeDamage(currentEatPlant.HP);  // 秒杀（伤害 = 植物当前血量）
                
                
                firstKillDone = true;

                Debug.Log("DavidZombie 首次秒杀植物并回血200，停止跑步");
            }
            else
            {
                // 后续吃植物：正常伤害
                currentEatPlant.TakeDamage(atkValue);
            }

            atkTimer = 0;
        }
    }

    void Run()
    {
        isRunning = true;
        anim.SetBool("isRunning", isRunning);
        moveSpeed *=  2;
    }
    void StopRun()
    {
        isRunning = false;
        anim.SetBool("isRunning", isRunning);
        moveSpeed /= 2;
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

    // 【新增】钢铁交互：丧失攻击能力 + 原地罚站 + Trigger "Iron"
    public void ApplyIronEffect()
    {
        if (Iron) return;  // 防止重复

        Iron = true;
        atkValue = 0;
        anim.SetTrigger("Iron");

        // 可选：停止移动（已在 MoveUpdate 检查 Iron）
        Debug.Log("DavidZombie 被钢铁交互，丧失攻击能力，原地罚站");
    }



}
