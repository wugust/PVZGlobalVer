using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq; // 使用 Linq 查询

public class SandStormManager : MonoBehaviour
{
    public static SandStormManager Instance;

    [Header("粒子")]
    public ParticleSystem sandParticleSystem;
    public float normalEmissionRate = 10f;
    public float stormEmissionRate = 50f;

    [Header("地图格子")]
    // 在编辑器挂好，使用二维数组 [行, 列] 来管理格子
    private Cell[,] cellGrid;
    private int maxRows = 5;
    private int maxCols = 9; // 明确指定为 9 列

    [Header("时间控制")]
    public float startDelay = 30f; // 关卡开始后延迟多久沙化才推进
    private bool isLevelActive = false;
    private float levelTimer = 0f;
    private bool hasFirstStormTriggered = false; // 是否已经触发过第一波沙尘

    [Header("沙化推进")]
    public float sandExpandInterval = 20f;
    private float expandTimer = 0f;

    [Header("沙尘暴事件")]
    public float minStormInterval = 30f;
    public float maxStormInterval = 60f;
    private float stormTimer = 0f;
    private float nextStormTime;

    public bool IsStormActive { get; private set; } = false;

    private void Awake()
    {
        Instance = this;

        SetParticleRate(normalEmissionRate);
        InitializeGrid();

        // 默认不自动播放：粒子播放完全由 GameManager 按关卡 envCount 控制
        if (sandParticleSystem != null)
        {
            var main = sandParticleSystem.main;
            main.playOnAwake = false;
            sandParticleSystem.Stop();
        }

        // 订阅 GameManager 事件（放 Awake：GameManager.Start 可能先把本物体 SetActive(false)，Start 会被跳过）
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPrepareComplete += OnLevelStart;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPrepareComplete -= OnLevelStart;
        }
    }

    /// <summary>
    /// 由 GameManager 按当前关卡 envCount 配置调用。
    /// active = true  → 播放粒子并启用管理器（属于该环境）
    /// active = false → 停止粒子并禁用管理器（不属于该环境）
    /// </summary>
    public void SetEnvironmentState(bool active)
    {
        gameObject.SetActive(active);
        if (sandParticleSystem != null)
        {
            if (active)
            {
                sandParticleSystem.Play();
                SetParticleRate(normalEmissionRate);
            }
            else
            {
                sandParticleSystem.Stop();
            }
        }
    }

    // 关卡正式开始 (PrepareUI 播放完成后)
    void OnLevelStart()
    {
        Debug.Log("[SandStormManager] 关卡开始，沙化将在 30 秒后推进...");
        isLevelActive = true;
        levelTimer = 0f;
    }

    // --- 健壮的网格初始化 ---
    void InitializeGrid()
    {
        // 1. 创建 5x9 的网格数组
        cellGrid = new Cell[maxRows, maxCols];

        // 2. 找到所有 Cell
        Cell[] rawCells = FindObjectsByType<Cell>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        // 3. 按行遍历 (Row 0 到 Row 4)
        for (int r = 0; r < maxRows; r++)
        {
            // 筛选出属于当前行的格子
            List<Cell> rowList = rawCells.Where(c => c.row == r).ToList();

            // 异常：如果某一行的格子数量不对，打印错误
            if (rowList.Count != maxCols)
            {
                Debug.LogError($"[地图检测] 第 {r} 行只有 {rowList.Count} 个格子，预期 {maxCols} 个格子，请检查场景摆放。");
                // 为了防止后续遍历出错，跳过该行
                continue;
            }

            // 4. 按列排序（X 轴从小到大）
            // 注意每一行的 X 是 -5.0 到 -5.1，只要比同一行最左边的大，就是 col 0
            rowList.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));

            // 5. 赋值逻辑坐标并存入缓存
            for (int c = 0; c < rowList.Count; c++)
            {
                Cell cell = rowList[c];
                cell.col = c; // 强制赋值 0, 1, 2... 8
                cellGrid[r, c] = cell; // 存入二维数组
            }
        }

        Debug.Log("[SandStormManager] 地图格子初始化校准完成。");
    }

    private void Update()
    {
        // 只有关卡开始后才推进
        if (!isLevelActive) return;

        float dt = Time.deltaTime;
        levelTimer += dt;

        // 1. 开局前 30 秒，先触发第一波沙尘暴
        if (!hasFirstStormTriggered)
        {
            if (levelTimer >= startDelay)
            {
                hasFirstStormTriggered = true;
                StartCoroutine(TriggerSandStormEvent()); // 触发第一波沙尘暴
                expandTimer = 0f; // 重置沙化计时，之后沙化也开始推进
                // 必须初始化下一次风暴的计时目标。
                // 否则 nextStormTime 保持默认 0，下一帧 stormTimer(>0) >= 0 立即成立，会紧接着再触发一次风暴，
                // 导致同一时刻生成两批沙暴僵尸（"StormZombie 生成两次"）。
                nextStormTime = Random.Range(minStormInterval, maxStormInterval);
            }
            return; // 前 30 秒内，不推进沙化，也不触发新沙尘暴
        }

        // 2. 沙化推进计时
        expandTimer += dt;
        if (expandTimer >= sandExpandInterval)
        {
            expandTimer = 0f;
            ExpandSand();
        }

        // 3. 沙尘暴计时
        stormTimer += dt;
        if (stormTimer >= nextStormTime)
        {
            stormTimer = 0f;
            nextStormTime = Random.Range(minStormInterval, maxStormInterval);
            // 沙尘暴协程
            StartCoroutine(TriggerSandStormEvent());
        }
    }

    // --- 沙化推进逻辑（统一计算）---
    void ExpandSand()
    {
        Dictionary<Cell, SandStage> nextStates = new Dictionary<Cell, SandStage>();

        for (int r = 0; r < maxRows; r++)
        {
            for (int c = 0; c < maxCols; c++)
            {
                Cell currentCell = GetCell(r, c);
                if (currentCell == null) continue;

                // 逻辑 A：若格子里有 DfTree，沙化停止推进
                if (currentCell.HasDfTree())
                {
                    // 即使防风树已损坏，也不会推进沙化，只要种着树就不推进
                    // 后续可执行消沙逻辑，DfTree 脚本自己会 Heal
                    continue;
                }

                SandStage currentStage = currentCell.currentSandStage;
                SandStage nextStage = currentStage;

                // ... (原有沙化判定逻辑，沙暴时 SandStage4 会降为 SandStage1) ...
                if (currentStage > SandStage.None && currentStage < SandStage.Stage4)
                {
                    nextStage = currentStage + 1;
                }
                else if (currentStage == SandStage.None)
                {
                    if (c == maxCols - 1) // 最右侧源头
                        nextStage = SandStage.Stage1;
                    else
                    {
                        Cell rightNeighbor = GetCell(r, c + 1);
                        if (rightNeighbor != null && rightNeighbor.currentSandStage == SandStage.Stage4)
                            nextStage = SandStage.Stage1;
                    }
                }

                if (nextStage != currentStage)
                {
                    nextStates.Add(currentCell, nextStage);
                }
            }
        }

        ApplySandChanges(nextStates);
    }

    void ApplySandChanges(Dictionary<Cell, SandStage> changes)
    {
        foreach (var kvp in changes)
        {
            Cell cell = kvp.Key;
            SandStage newStage = kvp.Value;

            cell.SetSandStage(newStage);

            // 逻辑 B：当格达到 Stage 4，检测并移除普通植物
            if (newStage == SandStage.Stage4)
            {
                // DfTree 在 ExpandSand 时已经阻止 stage 推进
                // 为了保险，这里手动处理，Cell 内部逻辑也会做
                cell.KillNonDfTreePlants();
            }
        }
    }

    // 工具: 获取指定格子的安全访问
    public Cell GetCell(int r, int c)
    {
        if (r < 0 || r >= maxRows || c < 0 || c >= maxCols) return null;
        return cellGrid[r, c];
    }

    // --- 消沙 (DfTree 每10秒调用) ---

    // 防风树调用，每10秒消沙
    public void HealRow(int r, int treeCol) // 这里的参数改为 int treeCol 更准确
    {
        // 遍历该行的所有格子
        for (int c = 0; c < maxCols; c++)
        {
            Cell cell = GetCell(r, c);
            if (cell == null) continue;

            // 规则：防风树当前列(treeCol) 及 左边(< treeCol) 消沙
            if (cell.col <= treeCol)
            {
                if (cell.currentSandStage > SandStage.None)
                {
                    cell.SetSandStage(cell.currentSandStage - 1);
                }
            }
        }
    }

    // 原有的沙尘暴事件，保持不动
    IEnumerator TriggerSandStormEvent()
    {
        // 防重叠：上一次沙尘暴还没结束（特效/生成中）时，忽略本次触发，避免重复生成沙暴僵尸
        if (IsStormActive) yield break;

        IsStormActive = true;
        Debug.Log("[SandStormManager] !!! 沙尘暴来袭 !!!");
        SetParticleRate(stormEmissionRate);

        int spawnCount = Random.Range(3, 6); // 3-5 只
        if (ZombieManager.Instance != null)
        {
            // 调用 ZombieManager 最新方法
            ZombieManager.Instance.SpawnStormZombies(spawnCount);
        }

        yield return new WaitForSeconds(5f); // 持续 5 秒特效

        SetParticleRate(normalEmissionRate);
        IsStormActive = false;

        // 重置计时，等待下一次风暴时间
    }

    void SetParticleRate(float rate)
    {
        if (sandParticleSystem != null)
        {
            var emission = sandParticleSystem.emission;
            emission.rateOverTime = rate;
        }
    }

    private void OnEnable()
    {
        // 脚本启用时，开始播放粒子
        if (sandParticleSystem != null)
        {
            sandParticleSystem.Play();
            SetParticleRate(normalEmissionRate); // 恢复默认浓度
        }
    }

    private void OnDisable()
    {
        // 脚本禁用，或游戏回菜单时，停止粒子系统
        if (sandParticleSystem != null)
        {
            // Stop() 会停止生成粒子，但屏幕中已有的粒子还会飘完消失，这是自然的
            sandParticleSystem.Stop();

            // 如果想要粒子"瞬间消失"，取消注释下面这行：
            // sandParticleSystem.Clear();
        }
    }
}
