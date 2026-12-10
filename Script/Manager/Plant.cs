using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Plant : MonoBehaviour
{
    public PlantState plantState = PlantState.Disable;

    protected PlantGrid myGrid;   // 植物所在的Grid
    public int row;  // 植物在第几行
    public int col;  // 植物在第几列

    public Animator anim;
    public GameObject Region;

    public int HP = 100;
    public int OriginHP;
    [Header("雷霆特效")]
    public GameObject thunderboltPrefab;
    public Transform thunderboltSpawnPoint;      // 雷霆特效生成位置（可挂载任意 Transform）
    [Header("紫卡相关属性")]
    public bool isPurplePlant = false;           // 是否紫卡植物（电力豌豆等）

    [Header("收获buff状态")]
    public int wheatBuffStacks = 0; // 当前叠加小麦的范围，实际计算只用1层
    public int riceBuffStacks = 0;  // 当前叠加浇水稻的范围，可无限叠加
    public int totalHarvestStacks = 0;  // 总收获buff层数 = 小麦 + 浇水稻
    public float attackMultiplier = 1f;  // 攻击乘数（Violaceus植物可修改）

    public float greenOnionBuffMultiplier = 1f;

    public void AddViolaceusBuff()
    {
        attackMultiplier = 1.2f;
    }

    public void RemoveViolaceusBuff()
    {
        attackMultiplier = 1f;
    }

    public void AddGreenOnionBuff(float mult)
    {
        greenOnionBuffMultiplier = mult;
    }

    public void RemoveGreenOnionBuff()
    {
        greenOnionBuffMultiplier = 1f;
    }

    public int GetAtkValue(int baseValue)
    {
        return Mathf.RoundToInt(baseValue * attackMultiplier * greenOnionBuffMultiplier);
    }

    [Header("光环视觉特效")]
    public GameObject guangHuanPrefab;   // 可在Inspector中拖入的光环预制体
    private GameObject currentGuangHuan; // 记录生成的实例，避免重复生成

    protected int currentMaxHP;     // 当前实际的血量上限
    public int MaxHP => currentMaxHP; // 该值只在外部给他回血时用于判断上限

    private void Awake()
    {
        anim = GetComponent<Animator>();
        
    }

    protected virtual void Start()
    {
        currentMaxHP = HP; // 初始化血量
        OriginHP = HP;
        TransitionToDisable();
    }
    public virtual void InitForPlant(int rowIndex, int colIndex)
    {
        this.row = rowIndex;
        this.col = colIndex;
        TransitionToEnable();
    }

    public enum PlantState
    {
        Disable,
        Enable
    }
    private void Update()
    {
        switch (plantState)
        {
            case PlantState.Disable:
                DisableUpdate();
                break;
            case PlantState.Enable:
                EnableUpdate();
                break;
            default:
                break;
        }
        
    }

    public void DisableUpdate()
    {
        
    }

    protected virtual void EnableUpdate()
    {
        
    }
    public void TransitionToDisable()
    {
        plantState = PlantState.Disable;

        // 骨骼动画植物（含 SkinnedMeshRenderer）：禁用动画前先更新一帧绑定骨骼姿势，
        // 否则未播放动画时骨骼未初始化，植物显示七零八散的一坨
        if (anim != null && anim.runtimeAnimatorController != null && GetComponentInChildren<SkinnedMeshRenderer>() != null)
        {
            anim.enabled = true;
            anim.Rebind();
            anim.Update(1f);
        }
        if (anim != null) anim.enabled = false;

        GetComponent<Collider2D>().enabled = false;
        if (Region != null)
        {
            Region.GetComponent<Collider2D>().enabled = false;
        }
        
    }
    [ContextMenu("种植植物")]
    public virtual void TransitionToEnable()
    {
        plantState = PlantState.Enable;
        GetComponent<Animator>().enabled = true;
        GetComponent<Collider2D>().enabled = true;

        if (Rice.GlobalRiceStacks > 0)
        {
            riceBuffStacks = Rice.GlobalRiceStacks;
            RefreshBuffEffects();
        }
            // 判断是否有region
        if (Region != null)
        {
            Region.GetComponent<Collider2D>().enabled = true;
            Region.GetComponent<DetectZombie>().SetRegion();
        }
    }

    public void TakeDamage(int damage)
    {
        this.HP -= damage;
        FlashHit();
        if (HP <= 0)
        {
            Die();
        }
    }

    [Header("受击闪光")]
    public float flashDuration = 0.15f;
    private Coroutine flashRoutine;
    private SpriteRenderer plantSR;
    private Material plantMat;
    private int highlightID;

    /// <summary>
    /// 受击闪光效果，设为 public 供外部调用，用于卡片预览闪烁。
    /// </summary>
    public void FlashHit()
    {
        if (plantSR == null)
        {
            plantSR = GetComponent<SpriteRenderer>();
            if (plantSR != null)
            {
                plantMat = plantSR.material;
                highlightID = Shader.PropertyToID("_Highlight");
            }
        }
        if (plantMat == null) return;
        Debug.Log("受击闪光");

        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        float half = flashDuration / 2f;

        for (float t = 0; t < half; t += Time.deltaTime)
        {
            plantMat.SetFloat(highlightID, 1f + t / half * 2f);
            yield return null;
        }
        for (float t = 0; t < half; t += Time.deltaTime)
        {
            plantMat.SetFloat(highlightID, 3f - t / half * 2f);
            yield return null;
        }

        plantMat.SetFloat(highlightID, 1f);
        flashRoutine = null;
    }
    protected virtual void Die()
    {
        // 找到父级 Cell 移除
        Cell cell = GetComponentInParent<Cell>();  // 假设 Plant 是 Cell 子物体，这里采用父子关系式查找
        if (cell != null)
        {
            cell.RemovePlant(this);
        }

        Destroy(gameObject);
    }

    // --- 收获buff接口 ---

    public void AddWheatBuff()
    {
        wheatBuffStacks++;
        RefreshBuffEffects();
    }

    public void RemoveWheatBuff()
    {
        wheatBuffStacks--;
        if (wheatBuffStacks < 0) wheatBuffStacks = 0;
        RefreshBuffEffects();
    }

    // 刷新所有的Buff属性加成
    // 【修复点】防止重复修改扣血 Bug
    public virtual void RefreshBuffEffects()
    {
        int wheatContribution = (Rice.GlobalRiceStacks > 0) ? 0 : (wheatBuffStacks > 0 ? 1 : 0);
        totalHarvestStacks = wheatContribution + riceBuffStacks;

        if (totalHarvestStacks > 0)
            ShowGuangHuan();
        else
            HideGuangHuan();

        // 1. 增加攻速
        if (anim != null)
        {
            anim.speed = 1.0f + (0.1f * totalHarvestStacks);
        }

        // 2. 上缴加血上限逻辑
        int oldMaxHP = currentMaxHP;
        currentMaxHP = OriginHP + (int)(OriginHP * 0.15f * totalHarvestStacks);

        // 根据加成的变化，血量增加15点，或失去那15点
        int hpDiff = currentMaxHP - oldMaxHP;

        if (hpDiff != 0)
        {
            // 同增同减，避免当前血量超出上限后无法回血的问题
            HP += hpDiff;

            // 保底机制，防止因为小麦（扣除Buff后）扣血植物直接死亡
            if (HP <= 0)
            {
                HP = 1;
            }

            // 确保血量上限
            if (HP > currentMaxHP)
            {
                HP = currentMaxHP;
            }
        }
    }

    // 提供一个获取被Buff影响后生产时间的方法
    public float GetProduceDuration(float baseDuration)
    {
        int wheatContribution = (Rice.GlobalRiceStacks > 0) ? 0 : (wheatBuffStacks > 0 ? 1 : 0);
        totalHarvestStacks = wheatContribution + riceBuffStacks;
        // 每层10%速度 = 时间缩短。公式：基础时间 / (1 + 0.1 * 层数)
        return baseDuration / (1f + 0.1f * totalHarvestStacks);
    }

    // 生成光环
    private void ShowGuangHuan()
    {
        if (guangHuanPrefab == null)
        {
            Debug.LogWarning($"[Plant] {gameObject.name} 未拖入 guangHuanPrefab，无法显示光环。");
            return;
        }

        if (currentGuangHuan == null)
        {
            // 获取影子的 Transform
            Transform shadowTrans = FindShadowTransform();

            // 在影子的位置生成，并作为影子的子物体（这样植物摇晃或移动时光环跟随）
            currentGuangHuan = Instantiate(guangHuanPrefab, shadowTrans.position, Quaternion.identity, shadowTrans);

            // 确保位置归零，不跟随影子偏移
            currentGuangHuan.transform.localPosition = Vector3.zero;
        }
    }

    // 隐藏/移除光环
    private void HideGuangHuan()
    {
        if (currentGuangHuan != null)
        {
            Destroy(currentGuangHuan);
            currentGuangHuan = null;
        }
    }

    // 查找名字为 shadow 的子物体
    private Transform FindShadowTransform()
    {
        // GetComponentsInChildren(true) 会查找所有层级的子物体（包括隐藏的）
        Transform[] allChildren = GetComponentsInChildren<Transform>(true);
        foreach (Transform child in allChildren)
        {
            // 转小写匹配，这样可以兼容 "Shadow", "shadow", "shadow_0" 等命名
            string lowerName = child.name.ToLower();
            if (lowerName.Contains("shadow"))
            {
                return child;
            }
        }

        // 保底机制：如果植物资源本身就没有将 shadow 命名子物体，就返回植物父节点的位置
        Debug.Log($"[Plant] {gameObject.name} 没找到名为 shadow 的子物体，光环将生成在父节点。");
        return this.transform;
    }

    public void BeBoom()
    {
        Debug.Log("被爆炸");
        Destroy(gameObject);
    }

    public void BeElectrified(float duration)
    {
        Debug.Log("被电晕");
        Stun(duration);

        if (thunderboltPrefab != null)
        {
            Vector3 spawnPos = thunderboltSpawnPoint != null ? thunderboltSpawnPoint.position : transform.position;
            GameObject fx = Instantiate(thunderboltPrefab, spawnPos, Quaternion.identity);
            Destroy(fx, duration);
        }
    }

    private Coroutine stunCoroutine;

    /// <summary>
    /// 停止动画：anim.speed = 0 会停帧，同时 animator.Update(0) 保持状态不产生变化
    /// </summary>
    public void Stun(float duration)
    {
        if (stunCoroutine != null)
        {
            StopCoroutine(stunCoroutine);
            stunCoroutine = null;
        }
        stunCoroutine = StartCoroutine(StunCoroutine(duration));
    }

    private IEnumerator StunCoroutine(float duration)
    {
        float originalSpeed = 1f;
        if (anim != null)
        {
            originalSpeed = anim.speed;
            anim.speed = 0f;
            anim.Update(0f);
        }

        yield return new WaitForSeconds(duration);

        if (anim != null)
            anim.speed = originalSpeed;

        stunCoroutine = null;
    }


}
