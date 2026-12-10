using UnityEngine;

/// <summary>
/// 雷电法王僵尸：攻击逻辑由动画事件触发 Prod()，而非 Tick 持续啃咬。
/// Prod() 被调用时：电击植物 10 秒（动画停顿） + 造成 300 点伤害。
/// </summary>
public class Thunderbolt : NewZombie
{
    private float loseHeadTimer = 0f;
    public GameObject Otto;            // 僵尸身上的 Otto 子物体（设 SetActive(false)）
    public GameObject OttoPrefab;      // 掉落物 Prefab（被击中时生成）
    public bool isOtto = true;

    private void Start()
    {
        anim = GetComponent<Animator>();
        currentHP = HP;
        if (anim != null)
            anim.SetBool("otto", true);
    }

    
    /// <summary>
    /// 被 ThunderBullet 命中时卸下 Otto 装备
    /// </summary>
    public void DropOtto()
    {
        if (anim != null)
            anim.SetBool("otto", false);

        // 隐藏僵尸身上的 Otto 子物体
        if (Otto != null && isOtto)
        {
        
            Otto.SetActive(false);
            isOtto = false;
            Debug.Log("卸下 Otto");
        
        

        // 造成自身伤害
        
        // 生成掉落物
            Instantiate(OttoPrefab, transform.position, Quaternion.identity);
        }
    }

    /// <summary>
    /// 由攻击动画事件帧调用
    /// </summary>
    public void Prod()
    {
        if (currentEatPlant == null) return;
        Debug.Log("捅人");

        currentEatPlant.BeElectrified(10f);
        currentEatPlant.TakeDamage(300);
    }

    // ---------- 覆盖父类攻击逻辑 ----------

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Plant")
        {
            Plant plant = collision.GetComponent<Plant>();
            if (plant == null) return;
            
            // 普通模式：见谁吃谁
            StartEating(plant);
            
        }
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        
        if (currentEatPlant == collision.GetComponent<Plant>())
        {
            anim.SetBool("isEating", false);
            zombieState = ZombieState.Move;
            currentEatPlant = null;
        }
    }

    private void StartEating(Plant plant)
    {
        anim.SetBool("isEating", true);
        zombieState = ZombieState.Eat;
        currentEatPlant = plant;
    }

    /// <summary>
    /// 重写 Update：Eat 状态不做 Tick 啃咬（由 Prod 动画事件驱动），其余逻辑与父类一致
    /// </summary>
    void Update()
    {
        // ------------------ 核心修改：沙尘暴冲锋逻辑 ------------------
        if (isStormMode)
        {
            // 1. 高速向左移动
            transform.Translate(Vector3.left * stormSpeed * Time.deltaTime);

            // 2. 检查是否到达目标点 (x <= 2.5)
            if (transform.position.x <= stormTargetX)
            {
                StopStormMode(); // 到达目的地，恢复正常
            }
            return; // 冲锋模式下，不执行下面的普通逻辑
        }
        // -----------------------------------------------------------

        switch (zombieState)
        {
            case ZombieState.Move:
                // 普通移动逻辑 (假设父类 Zombie 有基础移动，或者在这里写)
                break;
            case ZombieState.Eat:
                break;
            case ZombieState.Die:
                break;
        }

        // 掉头掉手逻辑
        if (!haveHead && zombieState != ZombieState.Die && currentHP > 0)
        {
            loseHeadTimer += Time.deltaTime;
            if (loseHeadTimer >= 1f)
            {
                TakeDamage(35);
                loseHeadTimer = 0f;
            }
        }
    }

    

    
}
