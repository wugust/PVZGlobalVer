using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BucketZombie : NewZombie
{
    public GameObject BucketIron;

    public bool bucket = true;

    // 桶的 SpriteRenderer 引用
    public SpriteRenderer bucketRenderer;

    // 桶的不同状态贴图（在 Inspector 配置）
    public Sprite[] bucketSprites;  // 0: 完好, 1: 受损, 2: 破损, 等

    private int currentBucketState = 0;  // 当前桶状态索引

    [Header("桶/部件按血量百分比切换（此僵尸 HP=1370）")]
    [Tooltip("HP 高于此百分比：桶完好（sprite 0）")]
    [Range(0f, 1f)] public float bucketFullThreshold = 0.73f;
    [Tooltip("HP 高于此百分比：桶受损（sprite 1）")]
    [Range(0f, 1f)] public float bucketMidThreshold = 0.47f;
    [Tooltip("HP 高于此百分比：桶破损（sprite 2）")]
    [Range(0f, 1f)] public float bucketBrokenThreshold = 0.2f;
    [Tooltip("HP 低于此百分比且环境含高炉(2)时掉桶；更低时掉手")]
    [Range(0f, 1f)] public float bucketDropThreshold = 0.11f;
    [Tooltip("HP 低于此百分比：掉头")]
    [Range(0f, 1f)] public float headDropThreshold = 0.06f;

    // Start is called before the first frame update
    void Start()
    {
        
        anim = GetComponent<Animator>();
        currentHP = HP;
        // 初始化桶的贴图
        UpdateBucketSprite();
    }

    // Update is called once per frame
    void Update()
    {
        base.Update(); // 调用基类 NewZombie.Update（移动/进食/掉件逻辑）。不能以空实现隐藏它，否则僵尸不会移动
    }
    private void UpdateBucketSprite()
    {
        if (bucketRenderer == null || bucketSprites == null || bucketSprites.Length == 0)
        {
            return;
        }

        // 确保索引有效
        int index = Mathf.Clamp(currentBucketState, 0, bucketSprites.Length - 1);
        bucketRenderer.sprite = bucketSprites[index];

        Debug.Log($"[BucketZombie] 桶状态切换为: {index}");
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

        // 桶状态按血量百分比切换（不再写死生命值绝对值）
        if (hpPercent > bucketFullThreshold)
        {
            currentBucketState = 0;  // 满桶
        }
        else if (hpPercent > bucketMidThreshold)
        {
            currentBucketState = 1;  // 中桶
        }
        else if (hpPercent > bucketBrokenThreshold)
        {
            currentBucketState = 2;  // 破桶
        }
        else if (hpPercent > bucketDropThreshold)
        {
            // 仅当前关卡环境包含 2（高炉）时才掉落铁桶
            if (ZombieManager.Instance != null && ZombieManager.Instance.CurrentLevelEnvContains(2))
                dropBucket();
        }
        if (hpPercent <= bucketDropThreshold && haveHand)
        {
            haveHand = false;
            GameObject go = GameObject.Instantiate(zombieHandPrefab, hand.transform.position, Quaternion.identity);
            Destroy(go, 2);
            LoseHand();

        }

        if (hpPercent <= headDropThreshold && haveHead)
        {
            haveHead = false;
            GameObject go = GameObject.Instantiate(zombieHeadPrefab, head.transform.position, Quaternion.identity);
            Destroy(go, 2);
            LoseHead();
            atkValue = 0;

        }

        UpdateBucketSprite();
    }

    private void LoseHand()
    {
        SetGroupActive(handObjects, false);
    }

    private void LoseHead()
    {
        // 使用 Inspector 指定的 headObjects 列表
        SetGroupActive(headObjects, false);
    }
    private void SetGroupActive(List<GameObject> group, bool active)
    {
        if (group == null) return;
        foreach (var go in group)
        {
            if (go == null) continue;
            // 对子物体进行 SetActive 简单可靠
            go.SetActive(active);
        }
    }
    public void dropBucket()
    {
        if(bucket == true) {
            if (BucketIron == null || head == null) return; // 空引用防御（如锥桶僵尸没有桶）
            GameObject go = GameObject.Instantiate(BucketIron, head.transform.position, Quaternion.identity);
            bucket = false;

            // 将子物体 ZOMBIE_BUCKET1 设为不可见/停用（对应"为 false"的意思）
            Transform bucketTransform = transform.Find("ZOMBIE_BUCKET1");
            if (bucketTransform == null)
            {
                // 根据场景情况兼容大小写命名
                bucketTransform = transform.Find("bucket1");
            }
            if (bucketTransform != null)
            {
                // 推荐关闭整个子物体，或只关闭 SpriteRenderer，可自行选择
                bucketTransform.gameObject.SetActive(false);

                // 同时处理 bucketRenderer 字段，确保同步关闭渲染
                if (bucketRenderer != null)
                {
                    bucketRenderer.enabled = false;
                }
            }
            else
            {
                Debug.LogWarning("[BucketZombie] dropBucket: 未找到 bucket 子物体，无法设为 false");
            }

        }
    }



}
