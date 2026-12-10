using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class GuguguZombie : Zombie
{

    public GameObject zombieHandPrefab;

    // Start is called before the first frame update
    public bool haveHand = true;

    private void Start()
    {
        anim = GetComponent<Animator>();
        rgd = GetComponent<Rigidbody2D>();
        originSpeed = MoveSpeed; 
    }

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
        // 如果被风暴吹走，则等待风暴吹走逻辑恢复原状态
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

    public override void Dead()
    {
        moveSpeed = 0;
        // 通知波次计数：不触发 OnDied 的话 aliveCount 不减，波次门控会卡住
        NotifyOnDied();
        
        GetComponent<Collider2D>().enabled = false;

        StartCoroutine(DelaySetSead()); // 启动延迟协程
    }

    // 延迟协程方法
    private IEnumerator DelaySetSead()
    {
        yield return new WaitForSeconds(1f);
        if (anim != null)
        {
            anim.SetBool("dead", true);
            releasebird();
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
            anim.SetBool("LoseHand", true);
        }

        if (hpPercent <= .3f && haveHead)
        {
            haveHead = false;
            GameObject go = GameObject.Instantiate(zombieHeadPrefab, transform.position, Quaternion.identity);
            Destroy(go, 2);
            anim.SetBool("LoseHead", true);
            atkValue = 0;
        }

    }




    public int release1stTime = 5;

    void MoveUpdate()
    {
        // 1. 获取当前的动画移动速度
        float currentAnimSpeed = anim.speed;

        // 2. 获取移动权重
        float curveWeight = anim.GetFloat("MoveWeight");

        // 3. 核心公式：
        // 最终速度 = 步幅因子 * 动画移动速度 * 移动权重
        float finalSpeed = strideFactor * currentAnimSpeed * curveWeight;

        // 4. 应用移动
        rgd.MovePosition(rgd.position + Vector2.left * Time.deltaTime * moveSpeed);
    }





    public GameObject SmZomPrefab;
    [Header("Spawn Point")]
    public Transform[] allPoints = new Transform[9];

    

    private void releasebird()
    {
        if (pos_row == 1)
        {
            release3to6down();
        } else if (pos_row == 5)
        {
            release3to6up();
        } else
        { 
            release3to9(); 
        }

    }

    private void release3to6down()
    {
        // 构建点4-9的目标可生成集合，实际从3开始
        List<int> availablePoints = new List<int> {  3, 4, 5, 6, 7, 8 };

        // 打乱顺序（洗牌算法）
        ShuffleList(availablePoints);

        // 确定生成数量（在3到6之间）
        int generateCount = Random.Range(3, 7); // 第二个参数为exclusive上限

        // 从洗牌后的前N个位置生成
        for (int i = 0; i < generateCount; i++)
        {
            // 获取当前索引对应的位置
            Transform spawnPoint = allPoints[availablePoints[i]];

            // 生成小僵尸
            Instantiate(SmZomPrefab, spawnPoint.position, spawnPoint.rotation);
            Debug.LogWarning("3to6down");
        }
    }

    private void release3to6up()
    {
        // 构建点1-6的目标可生成集合，实际从0开始
        List<int> availablePoints = new List<int> { 0, 1, 2, 3, 4, 5 };

        // 打乱顺序（洗牌算法）
        ShuffleList(availablePoints);

        // 确定生成数量（在3到6之间）
        int generateCount = Random.Range(3, 7); // 第二个参数为exclusive上限

        // 从洗牌后的前N个位置生成
        for (int i = 0; i < generateCount; i++)
        {
            // 获取当前索引对应的位置
            Transform spawnPoint = allPoints[availablePoints[i]];

            // 生成小僵尸
            Instantiate(SmZomPrefab, spawnPoint.position, spawnPoint.rotation);
            Debug.LogWarning("3to6up");
        }
    }

    private void release3to9()
    {
        // 构建点1-9的目标可生成集合，实际从0开始
        List<int> availablePoints = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8 };

        // 打乱顺序（洗牌算法）
        ShuffleList(availablePoints);

        // 确定生成数量（在3到9之间）
        int generateCount = Random.Range(3, 10); // 第二个参数为exclusive上限

        // 从洗牌后的前N个位置生成
        for (int i = 0; i < generateCount; i++)
        {
            // 获取当前索引对应的位置
            Transform spawnPoint = allPoints[availablePoints[i]];

            // 生成小僵尸
            Instantiate(SmZomPrefab, spawnPoint.position, spawnPoint.rotation);
            Debug.LogWarning("3to9");
        }
    }

    // 通用列表洗牌方法
    private void ShuffleList<T>(List<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = Random.Range(0, n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }



}
