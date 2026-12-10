using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrumZombie : NewZombie
{
    public bool 头盔 = true;
    public GameObject zombieHandPrefab;
    public GameObject 破头盔;
    // 添加一个开关，防止重复触发
    private bool isDrumming = false;

    // Start is called before the first frame update
    public bool haveHand = true;
    void Start()
    {
        rgd = GetComponent<Rigidbody2D>();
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

    //void MoveUpdate()
    //{

    //    rgd.MovePosition(rgd.position + Vector2.left * moveSpeed * Time.deltaTime);

    //}
    void MoveUpdate()
    {
        // 1. 获取当前的动画播放速度
        float currentAnimSpeed = anim.speed;

        // 2. 获取曲线权重
        float curveWeight = anim.GetFloat("MoveWeight");

        // 3. speed公式：
        // 最终速度 = 步幅因子 * 动画播放速度 * 曲线权重
        float finalSpeed = strideFactor * currentAnimSpeed * curveWeight;

        // 4. 应用移动
        rgd.MovePosition(rgd.position + Vector2.left * finalSpeed * Time.deltaTime);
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

    void DieUpdate()
    {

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


        if (currentHP <= 500 && 头盔)
        {
            
            anim.SetTrigger("break");
            
        }

        if (currentHP <= 300 && 头盔)
        {
            anim.SetTrigger("drop");
            头盔 = false;
            GameObject go = GameObject.Instantiate(破头盔, transform.position, Quaternion.identity);
            Destroy(go, 2);
        }
        if(currentHP <= 150 && !头盔 && haveHand)
        {
            anim.SetTrigger("hand");
            GameObject go = GameObject.Instantiate(zombieHandPrefab, transform.position, Quaternion.identity);
            Destroy(go, 2);
            haveHand = false;
        }

    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "drumStop")
        {
            anim.SetTrigger("stay");
            // 标记为开始敲鼓
            //isDrumming = true;

            //// 开启协程：开始计时循环
            //StartCoroutine(DrumLoop());
            // 取消之前的调用（以防万一）
            CancelInvoke("PlayDrum");

            // 参数含义：("方法名", 第一次调用的延迟时间, 之后每次调用的间隔时间)
            // 这里意思就是：0秒后(立刻)或者5秒后开始，每隔5秒调用一次 PlayDrum
            InvokeRepeating("PlayDrum", 5f, 5f);
        }
    }
    // 这是一个协程方法，专门用于处理时间循环
    IEnumerator DrumLoop()
    {
        // 这里是从0开始计时。
        // 如果你想一碰到就立刻敲第一下，把 PlayDrum() 写在 while 上面一行即可。

        while (true) // 死循环，只要对象还在，就会一直执行
        {
            // 1. 等待 5 秒
            yield return new WaitForSeconds(5f);

            // 2. 时间到，执行敲鼓逻辑
            PlayDrum();
        }
    }

    public void PlayDrum()
    {
        anim.SetTrigger("kick");
        SetSpeed();
        Debug.Log("敲鼓！");
    }

    public void SetSpeed()
    {
        if (ZombieManager.Instance != null)
        {
            ZombieManager.Instance.PlayDrum();
        }
    }

    public override void Dead()
    {
        // 通知波次计数：不触发 OnDied 的话 aliveCount 不减，波次门控会卡住
        NotifyOnDied();
        anim.speed = 0;
        DestroySelf();
        zombieState = ZombieState.Die;
    }

}
