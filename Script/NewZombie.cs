using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewZombie : Zombie
{
    [Header("沙尘暴冲锋设置")]
    public bool isStormMode = false;   // 是否处于暴躁冲锋状态

    [Header("部位设置")]
    public GameObject zombieHandPrefab;
    public List<GameObject> headObjects = new List<GameObject>();
    public List<GameObject> handObjects = new List<GameObject>();
    public Transform head;
    public Transform hand;
    public bool haveHand = true;
    float loseHeadTimer = 0f;
    private void Awake()
    {
        rgd = GetComponent<Rigidbody2D>();
        // anim 由 Inspector 拖拽授予（基类 public 字段）

        // 获取所有部位的 SpriteRenderer
        bodyRenderers = GetComponentsInChildren<SpriteRenderer>(true);

        // 初始化颜色数组（受击闪烁用）
        originalColors = new Color[bodyRenderers.Length];
        for (int i = 0; i < bodyRenderers.Length; i++)
        {
            originalColors[i] = bodyRenderers[i].color;
        }

        // 缓存 Shader 属性 ID
        flashAmountID = Shader.PropertyToID("_Highlight");
    }
    void Start()
    {
        
        currentHP = HP;
    }

    // Update is called once per frame
    protected void Update()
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
                transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
                break;
            case ZombieState.Eat:
                EatUpdate();
                break;
            case ZombieState.Die:
                break;
        }

        // 掉头掉手逻辑保持不变...
        CheckPartsStatus();
    }

    void CheckPartsStatus()
    {
        // ... (原有的掉头掉手代码，为了节省篇幅略去，保持你原有的即可) ...
        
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

    void EatUpdate()
    {
        atkTimer += Time.deltaTime;
        if (atkTimer > atkDuration && currentEatPlant != null)
        {
            AudioManager.Instance.PlayClip(Config.chomp);
            currentEatPlant.TakeDamage(atkValue);
            atkTimer = 0;
        }
    }

    // ------------------ 核心修改：碰撞检测 ------------------
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Plant")
        {
            Plant plant = collision.GetComponent<Plant>();
            if (plant == null) return;

            // 如果是冲锋模式
            if (isStormMode)
            {
                // 检查是否是 DfTree (塞罕坝人工林)
                DfTree tree = plant.GetComponent<DfTree>();

                if (tree != null)
                {
                    // 碰到了防护林：停车！开吃！
                    Debug.Log("沙尘僵尸撞到了防护林，停止冲锋！");
                    StopStormMode();
                    StartEating(plant);
                }
                else
                {
                    // 碰到了普通植物：无视！继续冲！
                    // 不调用 StartEating，直接穿过
                }
            }
            else
            {
                // 普通模式：见谁吃谁
                StartEating(plant);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Plant")
        {
            // 如果正在吃这个植物，且离开了它（植物死了或被铲了）
            if (currentEatPlant == collision.GetComponent<Plant>())
            {
                anim.SetBool("isEating", false);
                zombieState = ZombieState.Move; // 恢复移动状态
                currentEatPlant = null;
            }
        }
    }

    // 辅助方法：进入进食状态
    void StartEating(Plant plant)
    {
        anim.SetBool("isEating", true);
        TransitionToEat(); // 你的父类方法
        currentEatPlant = plant;
    }

    // 辅助方法：停止冲锋
    public void StopStormMode()
    {
        isStormMode = false;
        // 可以在这里加一个减速刹车的特效或动画
    }

    // 父类的 TakeDamage 和 Dead 保持不变...
    public override void TakeDamage(int damage)
    {
        if (currentHP <= 0) return;
        this.currentHP -= damage;

        if (currentHP <= 0)
        {
            currentHP = -1;
            Dead();
        }

        // 【新增】受到伤害时触发高亮特效
        if (flashCoroutine != null) StopCoroutine(flashCoroutine); // 如果正在闪，打断它重新闪
        flashCoroutine = StartCoroutine(HitFlashCoroutine());

        // 下面是你原有的掉部件逻辑
        if (currentHP <= 0) return;

        float hpPercent = currentHP * 1f / HP;
        if (hpPercent <= 0.5f && haveHand)
        {
            haveHand = false;
            if (zombieHandPrefab)
            {
                GameObject go = Instantiate(zombieHandPrefab, hand.transform.position, Quaternion.identity);
                Destroy(go, 2);
            }
            LoseHand();
        }
        if (hpPercent <= .3f && haveHead)
        {
            haveHead = false;
            GameObject go = GameObject.Instantiate(zombieHeadPrefab, head.transform.position, Quaternion.identity);
            LoseHead();
            atkValue = 0;
        }
    }

    private void LoseHand() { SetGroupActive(handObjects, false); }
    private void LoseHead() { SetGroupActive(headObjects, false); }

    private void SetGroupActive(List<GameObject> group, bool active)
    {
        if (group == null) return;
        foreach (var go in group)
        {
            if (go == null) continue;
            // 如果子物体属于同一 prefab 实例，直接 SetActive 最简单可靠
            go.SetActive(active);
        }
    }

    // 获取 Shader 中 FlashAmount 属性的 ID（比直接用字符串查找性能高很多）
    private int flashAmountID;

    public override IEnumerator HitFlashCoroutine()
    {
        float halfDuration = flashDuration / 2f;

        for (float t = 0; t < halfDuration; t += Time.deltaTime)
        {
            float lerp = t / halfDuration;
            SetFlashAmount(1f + lerp * 2f);
            yield return null;
        }

        for (float t = 0; t < halfDuration; t += Time.deltaTime)
        {
            float lerp = t / halfDuration;
            SetFlashAmount(3f - lerp * 2f);
            yield return null;
        }

        SetFlashAmount(1f);

        flashCoroutine = null;
    }

    // 辅助方法：统一设置所有子物体的材质属性
    private void SetFlashAmount(float amount)
    {
        foreach (var sr in bodyRenderers)
        {
            // 确保渲染器和材质存在
            if (sr != null && sr.material != null)
            {
                // 修改材质中的 _FlashAmount 值
                sr.material.SetFloat(flashAmountID, amount);
            }
        }
    }

    public override void BeBlast()
    {
        Debug.Log("灰烬触发");
        // 通知波次计数：被灰烬的僵尸也算离开当前波次，否则 aliveCount 不减波次会卡住
        NotifyOnDied();
        if(Ashes == null)
    {
            Debug.LogError("NewZombie 的 Ashes 字段未赋值！请在预制体上拖入灰烬 Prefab");
            Destroy(gameObject);   // 至少把僵尸销毁，避免卡住
            return;
        }

        if (AshesPoint == null)
        {
            Debug.LogWarning("AshesPoint 未赋值，将使用僵尸自身位置");
            AshesPoint = transform;
        }

        GameObject go = Instantiate(Ashes, AshesPoint.position, Quaternion.identity);
        Debug.Log("灰烬实例化成功！");
        Destroy(this.gameObject);
    }

    //小米标记系统已上移至基类 Zombie，NewZombie 直接继承使用
    public void EatAtk()
    {
        currentEatPlant.TakeDamage(50);
        AudioManager.Instance.PlayClip(Config.chomp);
    }

}