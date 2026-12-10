using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ZombieState
{
    Move,
    Eat,
    Die
}


public class Zombie : MonoBehaviour
{
    public ZombieState zombieState = ZombieState.Move;

    public delegate void DiedHandler(GameObject zombie);
    public event DiedHandler OnDied;

    /// <summary>
    /// 供基类内部及子类触发 OnDied 事件（事件只能在其声明类型内 invoke，
    /// 子类需通过本方法通知波次计数）
    /// </summary>
    protected void NotifyOnDied()
    {
        OnDied?.Invoke(gameObject);
    }
    public Rigidbody2D rgd;
    public float moveSpeed = 1.2f;
    public Animator anim;
    public float originAnimSpeed = 1.0f;

    public float MoveSpeed = 1.2f;
    public float originSpeed = 1.2f;
    // 这里不再叫 moveSpeed，改叫 strideFactor (步幅因子)
    // 意思大概是：在动画标准速度下，每秒移动的基准距离
    public float strideFactor = 0.5f;
    public float originFactor = 0.5f;

    public int pos_row;

    public int atkValue = 30;
    public float atkDuration = 2;
    public float atkTimer = 0;

    public Plant currentEatPlant;

    public int HP = 270;
    public int currentHP;
    public GameObject zombieHeadPrefab;
    public GameObject DizzyPrefab;
    public Transform DizzyTrans;
    public GameObject vineBindPrefab;
    public Transform vineBindBone;
    public GameObject SpeedEffect;

    public bool haveHead = true;
    public bool Didao = false;

    private Coroutine speedBuffCoroutine; // 记录倒计时协程

    private void Awake()
    {
        rgd = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        currentHP = HP;
        originSpeed = MoveSpeed;
        // 【新增】获取自己及所有子物体身上的 SpriteRenderer
        bodyRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        // 初始化颜色数组
        originalColors = new Color[bodyRenderers.Length];
        for (int i = 0; i < bodyRenderers.Length; i++)
        {
            originalColors[i] = bodyRenderers[i].color; // 记录每个部位原本的颜色
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
        if (anim != null)
        {
            originAnimSpeed = anim.speed; // 通常默认是 1
        }
    }

    // Update is called once per frame
    void Update()
    {
        switch(zombieState)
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
        // 如果被风吹，优先处理风吹逻辑，覆盖原有状态机
        if (isBlownByStorm)
        {
            StormMoveUpdate();
            return;
        }

        switch (zombieState)
        {
            case ZombieState.Move:
                MoveUpdate();
                break;
                // ... 其他 case ...
        }

    }

    void MoveUpdate()
    {
        // 1. 获取当前的动画播放速度
        float currentAnimSpeed = anim.speed;

        // 2. 获取曲线权重
        float curveWeight = anim.GetFloat("MoveWeight");

        // 3. 核心公式：
        // 最终速度 = 步幅因子 * 动画播放速度 * 曲线权重
        float finalSpeed = strideFactor * currentAnimSpeed * curveWeight;

        // 4. 应用移动
        rgd.MovePosition(rgd.position + Vector2.left * Time.deltaTime*moveSpeed);
    }

    //private void OnAnimatorMove()
    //{
    //    if (zombieState == ZombieState.Move && !isBlownByStorm)  // 正常走路时用 Root Motion
    //    {
    //        // 应用动画位移到 Rigidbody（物理正确）
    //        Vector3 position = rgd.position;
    //        position += anim.deltaPosition;  // 动画本帧位移
    //        rgd.MovePosition(position);

    //        // 可加速度限制或平滑
    //        // if (anim.GetCurrentAnimatorStateInfo(0).IsName("Walk"))
    //        // {
    //        //     rgd.velocity = new Vector2(anim.deltaPosition.x / Time.deltaTime, rgd.velocity.y);
    //        // }
    //    }
    //}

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

    void DieUpdate()
    {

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
            currentEatPlant = collision.GetComponent <Plant>();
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

    public void TransitionToEat()
    {
        zombieState = ZombieState.Eat;
        atkTimer = 0;
    }
    public void SpeedBuff(float duration, float multiplier)
    {
        // 1. 如果正在加速，先重置倒计时
        if (speedBuffCoroutine != null) StopCoroutine(speedBuffCoroutine);

        // 2. 设置为 (原始速度 * multipulier倍)
        moveSpeed = originSpeed * multiplier;
        if (anim != null)
        {
            anim.speed = originAnimSpeed * multiplier;
        }
        Debug.Log("初始动画速度" + originAnimSpeed);
        if (SpeedEffect != null)
        {
            GameObject sp = Instantiate(SpeedEffect, transform.position, Quaternion.identity, transform);
            Destroy(sp, duration); // 特效持续时间和加速时间保持一致比较好
        }
        // 3. 开启3秒倒计时
        speedBuffCoroutine = StartCoroutine(ResetSpeedRoutine(duration));

        
    }

    // 新增：倒计时逻辑
    IEnumerator ResetSpeedRoutine(float duration)
    {
        yield return new WaitForSeconds(duration);
        moveSpeed = originSpeed; // 恢复原始速度
        // --- 【新增】恢复动画播放速度 ---
        if (anim != null)
        {
            anim.speed = originAnimSpeed;
        }
        speedBuffCoroutine = null;
    }
    public virtual void TakeDamage(int damage)
    {
        if (currentHP <= 0) return;
        this.currentHP -= damage;

        // 【新增】受到伤害时触发高亮特效
        if (flashCoroutine != null) StopCoroutine(flashCoroutine); // 如果正在闪，打断它重新闪
        flashCoroutine = StartCoroutine(HitFlashCoroutine());

        if (currentHP <= 0)
        {
            currentHP = -1;
            Dead();
        }

        float hpPercent = currentHP*1f / HP;
        
        if (hpPercent <= .3f && haveHead)
        {
            haveHead = false;
            GameObject go = GameObject.Instantiate(zombieHeadPrefab, transform.position, Quaternion.identity);
            Destroy(go, 2);
            anim.SetBool("LoseHead", true);
            atkValue = 0;
            DelayedDeadCoroutine(3);
        }
        
    }

    public virtual void Dead()
    {
        moveSpeed = 0;
        zombieState = ZombieState.Die;

        // 清除 Stun 协程，防止死亡后 Stun 恢复覆盖死亡状态
        if (stunCoroutine != null)
        {
            StopCoroutine(stunCoroutine);
            stunCoroutine = null;
        }

        OnDied?.Invoke(gameObject);
        // ... 其他死亡逻辑 ...
        anim.SetTrigger("Die");
        DestroySelf();
        if (ZombieManager.Instance != null)
        {
            ZombieManager.Instance.zombieList.Remove(this);
        }
    }
    protected virtual void DestroySelf()
    {
        Destroy(gameObject,2);
    }

    protected virtual void DestroySelfAfterDelay()
    {

    }
    public virtual void Dizzy(float duration)
    {
        StartCoroutine(DizzyCoroutine(duration));
        Debug.Log("StartCoroutine");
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

    public IEnumerator DelayedDeadCoroutine(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        // 最终在触发前再次确认 atkValue 仍为 0（以防在等待期间被恢复）
        Dead();
        
    }
    public void TeleportTo(Vector2 worldPos, bool keepZ = true)
    {
        // 设置 transform
        float z = transform.position.z;
        transform.position = new Vector3(worldPos.x, worldPos.y, keepZ ? z : 0f);

        // 如果有刚体，同步刚体位置并清零速度，避免物理残留
        if (rgd != null)
        {
            rgd.position = worldPos;
            rgd.velocity = Vector2.zero;
            rgd.angularVelocity = 0f;
        }
    }

    public void TeleportAndFreeze(Vector2 pos, float freezeSeconds = 0.05f, bool keepSameZ = true)
    {
        StartCoroutine(TeleportAndFreezeCoroutine(pos, freezeSeconds, keepSameZ));
    }

    private IEnumerator TeleportAndFreezeCoroutine(Vector2 pos, float freezeSeconds, bool keepSameZ)
    {
        // 保存状态
        Rigidbody2D rb = rgd;
        float oldMoveSpeed = moveSpeed;
        bool hadSimulated = rb != null ? rb.simulated : false;

        // 禁止物理仿真并清零速度，避免下一帧覆盖
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = false;
        }

        // 禁止脚本移动
        moveSpeed = 0f;

        // 设置 transform 与 刚体 位置
        Vector3 newPos3 = new Vector3(pos.x, pos.y, transform.position.z);
        transform.position = newPos3;
        if (rb != null)
        {
            rb.position = new Vector2(newPos3.x, newPos3.y);
        }

        // 等待短时间，确保外部逻辑不会在下一帧覆盖（可调整 freezeSeconds）
        yield return new WaitForSeconds(freezeSeconds);

        // 恢复状态
        moveSpeed = oldMoveSpeed;
        if (rb != null)
        {
            rb.simulated = hadSimulated;
            // 清零速度以防残留
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    //// 在 ZombieState 枚举中其实不需要加状态，用布尔值控制更灵活
    
        [Header("沙尘暴状态")]
        public bool isBlownByStorm = false;
        public float stormTargetX = 0.8f; // 目标X坐标
        public float stormSpeed = 5f;     // 被吹时的速度

        // ... Update 中 ...
        

        // 被风吹时的移动逻辑
        public void StormMoveUpdate()
        {
            // 向左快速移动
            transform.position += Vector3.left * stormSpeed * Time.deltaTime;

            // 检测是否到达目标 X 轴 (0.8)
            if (transform.position.x <= stormTargetX)
            {
                EndStormState();
            }
        }

        // 开启被风吹状态
        public void StartStormState()
        {
            isBlownByStorm = true;
            if (anim != null) anim.speed = 0; // 暂停动画

            // 可以在这里关闭常规攻击碰撞，或者在 OnTriggerEnter 做特殊判断
        }

        // 结束被风吹状态
        public void EndStormState()
        {
            if (!isBlownByStorm) return; // 防止重复调用

            isBlownByStorm = false;
            if (anim != null) anim.speed = 1; // 恢复动画
                                              // 恢复正常移动状态
            zombieState = ZombieState.Move;
        }

    // 添加到 Zombie 类中（在类末尾或合适位置）
    private Coroutine stunCoroutine;

    /// <summary>
    /// 外部调用：使僵尸顿帧（暂停动画与移动）指定秒数
    /// </summary>
    public void Stun(float duration)
    {
        if (zombieState == ZombieState.Die) return;

        // 如果已经有未完成的顿帧协程，先停止它再启动新的
        if (stunCoroutine != null)
        {
            StopCoroutine(stunCoroutine);
            stunCoroutine = null;
        }
        stunCoroutine = StartCoroutine(StunCoroutine(duration));
    }

    private IEnumerator StunCoroutine(float duration)
    {
        // 保存当前状态
        float originalSpeed = moveSpeed;
        float originalAnimSpeed = 1f;
        if (anim != null) originalAnimSpeed = anim.speed;

        // 应用顿帧：停止移动与动画
        moveSpeed = 0f;
        if (anim != null) anim.speed = 0f;

        yield return new WaitForSeconds(duration);

        // 恢复（如果对象已经死亡或销毁，这些赋值会被忽略）
        moveSpeed = originalSpeed;
        if (anim != null) anim.speed = originalAnimSpeed;

        stunCoroutine = null;
    }

    private Coroutine vineBindCoroutine;

    public void Bind(float duration, int damagePerSec)
    {
        if (vineBindCoroutine != null)
            StopCoroutine(vineBindCoroutine);

        vineBindCoroutine = StartCoroutine(VineBindCoroutine(duration, damagePerSec));
    }

    private IEnumerator VineBindCoroutine(float duration, int damagePerSec)
    {
        Stun(duration);

        GameObject vineObj = null;
        if (vineBindPrefab != null && vineBindBone != null)
        {
            vineObj = Instantiate(vineBindPrefab, vineBindBone.position, Quaternion.identity, vineBindBone);
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            yield return new WaitForSeconds(1f);
            elapsed += 1f;
            TakeDamage(damagePerSec);
        }

        if (vineObj != null)
            Destroy(vineObj);

        vineBindCoroutine = null;
    }

    [Header("受击高亮设置")]
    public Color flashColor = new Color(1f, 0.5f, 0.5f, 1f); // 默认高亮颜色(偏红/白)
    public float flashDuration = 0.15f; // 整个闪烁过程的时间(秒)

    public SpriteRenderer[] bodyRenderers; // 存放所有子物体的渲染器
    public Color[] originalColors;         // 存放子物体的原始颜色
    public Coroutine flashCoroutine;       // 记录当前的闪烁协程，防止多次受击闪烁冲突

    // 新增：受击闪烁平滑过渡协程
    public virtual IEnumerator HitFlashCoroutine()
    {
        float halfDuration = flashDuration / 2f;

        // 阶段 1：从正常颜色渐变到高亮颜色
        for (float t = 0; t < halfDuration; t += Time.deltaTime)
        {
            float lerp = t / halfDuration;
            for (int i = 0; i < bodyRenderers.Length; i++)
            {
                // 注意：必须加 != null 判断。因为有些部件可能在战斗中被打掉销毁了
                if (bodyRenderers[i] != null)
                {
                    bodyRenderers[i].color = Color.Lerp(originalColors[i], flashColor, lerp);
                }
            }
            yield return null; // 等待下一帧
        }

        // 阶段 2：从高亮颜色渐变回正常颜色
        for (float t = 0; t < halfDuration; t += Time.deltaTime)
        {
            float lerp = t / halfDuration;
            for (int i = 0; i < bodyRenderers.Length; i++)
            {
                if (bodyRenderers[i] != null)
                {
                    bodyRenderers[i].color = Color.Lerp(flashColor, originalColors[i], lerp);
                }
            }
            yield return null;
        }

        // 阶段 3：确保最终完美恢复到初始颜色，防止浮点数误差
        for (int i = 0; i < bodyRenderers.Length; i++)
        {
            if (bodyRenderers[i] != null)
            {
                bodyRenderers[i].color = originalColors[i];
            }
        }

        flashCoroutine = null;
    }

    //灰烬实现代码

    public GameObject Ashes;
    public Transform AshesPoint;

    public virtual void BeBlast()
    {
        Debug.Log("灰烬触发");
        // 通知波次计数：被灰烬的僵尸也算作离开当前波次，
        // 否则 aliveCount 不减，波次门控 while (aliveCount > 0) 会永远卡住
        OnDied?.Invoke(gameObject);
        if (Ashes != null)
        {
            GameObject go = Instantiate(Ashes, AshesPoint.position, Quaternion.identity);
            Debug.Log("灰烬实例化");
            Destroy(this.gameObject);
        }
    }

    public void Knockback(float distance)
    {
        if (anim == null) anim = GetComponent<Animator>();

        // 打断上一次未完成的击退，防止多个击退叠加互相覆盖
        transform.DOKill();

        // 1. 停止动画播放
        // 记录"非零"的原始速度：并发击退时第二次调用读到的是 0，
        // 若直接保存 0，落地后会把动画永久停在 0 速；这里回退到初始速度
        float originalSpeed = anim.speed > 0 ? anim.speed : originAnimSpeed;
        anim.speed = 0;

        // 2. 计算目标位置 (右方是正方向，击退通常是向右)
        Vector3 targetPos = transform.position + new Vector3(distance, 0, 0);

        // 3. 执行抛物线跳跃 (DOJump)
        // 参数：目标点, 跳跃高度, 跳跃次数, 持续时间
        transform.DOJump(targetPos, 0.5f, 1, 0.5f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() => {
                // 4. 落地后恢复动画
                anim.speed = originalSpeed;
            });
    }

    public void HealByPercent(float percent)
    {
        currentHP += (int)(HP * percent);
        if (currentHP > HP)
        {
            currentHP = HP;
            healing();
        }
    }
    public GameObject HealPrefab;
    public Transform healSpawnPoint;
    public void healing()
    {
        if (HealPrefab == null || healSpawnPoint == null) return;

        // 在生产点的位置生成
        Instantiate(HealPrefab, healSpawnPoint.position, healSpawnPoint.rotation);
    

    }

    // 小米标记
    public void MarkAsMi()
    {
        anim.SetBool("IsMi", true);
    }

    // 小米标记系统
    [Header("小米标记系统")]
    public GameObject milletMarkPrefab;
    public List<Transform> markTargetParts = new List<Transform>();
    public int maxMarkCount = 3;
    public float markLifetime = 8f;

    private int currentMarkCount = 0;
    private List<GameObject> activeMarks = new List<GameObject>();
    private List<Transform> usedParts = new List<Transform>();
    public GameObject boomPre;

    /// <summary>
    /// 外部调用：给僵尸身上随机部位贴一个小米标记。
    /// 累计贴满 maxMarkCount 个后：眩晕 0.5s、清除所有标记、原地爆炸（boomPre）。
    /// </summary>
    public void ApplyMilletMark()
    {
        if (currentMarkCount >= maxMarkCount || zombieState == ZombieState.Die)
            return;

        // 从未被标记过的部位中随机选一个
        List<Transform> availableParts = new List<Transform>();
        foreach (var part in markTargetParts)
        {
            if (part != null && !usedParts.Contains(part))
                availableParts.Add(part);
        }

        // 所有部位都用过了 -> 重置再选
        if (availableParts.Count == 0)
        {
            if (markTargetParts.Count == 0)
                return;
            usedParts.Clear();
            availableParts.AddRange(markTargetParts);
        }

        Transform chosenPart = availableParts[Random.Range(0, availableParts.Count)];
        usedParts.Add(chosenPart);

        if (milletMarkPrefab != null && chosenPart != null)
        {
            GameObject mark = Instantiate(milletMarkPrefab, chosenPart.position, Quaternion.identity, chosenPart);

            // 让标记的渲染层级与父部位保持一致（仅比父部位高一层）
            SpriteRenderer parentSR = chosenPart.GetComponent<SpriteRenderer>();
            SpriteRenderer markSR = mark.GetComponent<SpriteRenderer>();
            if (parentSR != null && markSR != null)
            {
                markSR.sortingLayerID = parentSR.sortingLayerID;
                markSR.sortingOrder = parentSR.sortingOrder + 1;
            }

            activeMarks.Add(mark);
            Destroy(mark, markLifetime);
        }

        currentMarkCount++;

        // 集满 maxMarkCount 个标记 -> 触发连锁效果
        if (currentMarkCount >= maxMarkCount) 
        {
            
            ClearAllMarks();
            currentMarkCount = 0;
            if (boomPre != null)
            {
                Instantiate(boomPre, transform.position, Quaternion.identity);
            }
            usedParts.Clear();
        }
    }

    // 清除身上所有已挂载的小米标记
    private void ClearAllMarks()
    {
        foreach (var mark in activeMarks)
        {
            if (mark != null)
                Destroy(mark);
        }
        activeMarks.Clear();
    }




}
