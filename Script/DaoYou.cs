using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DaoYou : Zombie
{
    public GameObject travel1;
    public GameObject travel2;
    public GameObject travel3;

    private GameObject[] travelInstances = new GameObject[3];


    void Start()
    {
        rgd = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        currentHP = HP;

        Vector3 startPos = transform.position;
        float interval = 1f;

        // 依次生成三个 prefab，并保存引用
        GameObject[] prefabs = { travel1, travel2, travel3 };
        for (int i = 0; i < prefabs.Length; i++)
        {
            if (prefabs[i] == null) continue;
            Vector3 spawnPos = startPos + new Vector3(interval * (i + 1), -0.18f, 0);
            travelInstances[i] = Instantiate(prefabs[i], spawnPos, Quaternion.identity);
        }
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
    public GameObject zombieHandPrefab;

    // Start is called before the first frame update
    public bool haveHand = true;

    public override void Dead()
    {
        moveSpeed = 0;
        // 通知波次计数：不触发 OnDied 的话 aliveCount 不减，波次门控会卡住
        NotifyOnDied();
        anim.SetTrigger("Die");
        DestroySelfAfterDelay();
        GetComponent<Collider2D>().enabled = false;

        // 计算整数区间：从 (pos_row - 5) 到 (pos_row - 1)（包含两端），共5个整数
        int min = pos_row - 5;
        int max = pos_row - 1;
        List<int> rows = new List<int>();
        for (int v = min; v <= max; v++)
        {
            rows.Add(v);
        }

        // 打乱并取前三个，保证不重复
        for (int i = rows.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int tmp = rows[i];
            rows[i] = rows[j];
            rows[j] = tmp;
        }

        // 取前三个（如果不足则按已有数量分配）
        int assignCount = Mathf.Min(3, rows.Count);
        for (int i = 0; i < assignCount; i++)
        {
            GameObject travel = travelInstances[i];
            if (travel == null) continue;

            // 给 travel 添加或获取 yMove 脚本，并按目标行号移动（y 对齐场景 Cell）
            yMove mover = travel.GetComponent<yMove>();
            if (mover == null) mover = travel.AddComponent<yMove>();
            mover.targetRow = rows[i];
            mover.moveDuration = 1.0f; // 可按需调整时长
            mover.BeginMove();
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
    void MoveUpdate()
    {
        rgd.MovePosition(rgd.position + Vector2.left * moveSpeed * Time.deltaTime);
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


}
