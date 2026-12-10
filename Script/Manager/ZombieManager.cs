using System.Collections;
using System.Collections.Generic;
using UnityEngine;

enum SpawnState
{
    NotStart,
    Spawning,
    End
}

public class ZombieManager : MonoBehaviour
{
    public static ZombieManager Instance { get; private set; }

    /// <summary>当前波次生成的波次配置，环境/沙暴系统按波判断用</summary>
    public static LevelItem CurrentWave;

    /// <summary>选关界面传入的待选关卡数据（跨场景传入），选关场景 -> 战斗场景。-1 表示未设置</summary>
    private static int pendingModeId = -1;
    private static int pendingLevelId = -1;

    /// <summary>
    /// 选关场景专用：静态传参，战斗场景启动时自动应用。
    /// 在加载战斗场景之前调用，ZombieManager.Awake 会自动应用该参数。
    /// 例：冒险模式第二关 => SetPendingLevel(1, 2)；挑战模式第一关 => SetPendingLevel(2, 1)
    /// </summary>
    public static void SetPendingLevel(int modeId, int levelId)
    {
        pendingModeId = modeId;
        pendingLevelId = levelId;
    }

    /// <summary>每波开始生成时的回调，参数为该波配置，GameManager 据此切换环境</summary>
    public event System.Action<LevelItem> OnWaveStart;

    /// <summary>
    /// 每波僵尸死亡回调（UIManager 订阅后驱动进度条）。
    /// 参数：当前波配置 + 该波当前剩余存活数（含刚死的这只减一后的值）。
    /// </summary>
    public event System.Action<LevelItem, int> OnWaveZombieDied;

    /// <summary>当前波已生成僵尸总数（本波 SpawnWave 生成计数，沙暴/临时生成不计入）</summary>
    public int CurrentWaveTotalCount { get; private set; }

    private SpawnState spawnState = SpawnState.NotStart;

    public List<Zombie> zombieList = new List<Zombie>();
    public GameManager gameManager;

    public Transform[] spawnPointList;

    [Header("关卡配置（Excel 生成：Assets/Resources/Level.asset）")]
    public LevelData levelData;
    public int currentLevelId = 1;      // 当前关卡 id（对应 Excel 的 levelId，选关界面 SetLevel 设置）
    public int currentModeId = 1;       // 当前关卡类型/模式 id（对应 Excel 的 id，1=冒险模式 2=挑战模式）

    [Header("僵尸质量池（Inspector 拖拽，1最弱~5最强）")]
    public List<GameObject> level1Zombies = new List<GameObject>();
    public List<GameObject> level2Zombies = new List<GameObject>();
    public List<GameObject> level3Zombies = new List<GameObject>();
    public List<GameObject> level4Zombies = new List<GameObject>();
    public List<GameObject> level5Zombies = new List<GameObject>();

    [Header("僵尸类型映射（Inspector 拖拽，typeId 0~11，0=默认可动僵尸）")]
    public List<ZombieTypeEntry> typePrefabs = new List<ZombieTypeEntry>();

    /// <summary>僵尸类型总数（typeId 0~11 共 12 种）</summary>
    private const int ZombieTypeCount = 12;

    /// <summary>按质量等级获取对应的僵尸池</summary>
    public List<GameObject> GetLevelList(int level)
    {
        switch (level)
        {
            case 1: return level1Zombies;
            case 2: return level2Zombies;
            case 3: return level3Zombies;
            case 4: return level4Zombies;
            case 5: return level5Zombies;
            default: return null;
        }
    }

    [Header("沙暴相关")]
    public GameObject zombiePrefab;     // 普通僵尸（SpawnStormZombies 使用）

    [Header("进度条相关")]
    public PvZProgressBar progressBar;
    public float startDelay = 30f;      // 关卡开始等待时间

    // SpawnWaveByQuality 临时生成时的生成间隔
    private const float ADHOC_SPAWN_MIN = 3f;
    private const float ADHOC_SPAWN_MAX = 5f;

    private void Awake()
    {
        Instance = this;

        // 应用选关界面传入的待选关卡数据（应用后清空防止下次加载误用）
        if (pendingModeId >= 0 && pendingLevelId >= 0)
        {
            currentModeId = pendingModeId;
            currentLevelId = pendingLevelId;
            pendingModeId = -1;
            pendingLevelId = -1;
            Debug.Log($"[ZombieManager] 已应用选关参数：模式 {currentModeId} 第 {currentLevelId} 关");
        }

        if (levelData == null)
        {
            levelData = Resources.Load<LevelData>("Level");
        }

        if (progressBar != null)
        {
            progressBar.OnBigWaveTriggered += OnBigWaveUIReady;
        }
    }

    private void Start()
    {
        
    }

    // 当前关卡（currentModeId + currentLevelId）的环境是否包含指定 envCount（0无 1沙 2高炉 3丰收雨）
    public bool CurrentLevelEnvContains(int env)
    {
        if (levelData == null) return false;

        foreach (LevelItem item in levelData.levelDataList)
        {
            if (item.id == currentModeId && item.levelId == currentLevelId && item.HasEnv(env))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>当前波次（SpawnWave 正在生成的这一波）的环境是否包含指定数字，按波判断，沙暴系统用</summary>
    public bool CurrentWaveEnvContains(int env)
    {
        return CurrentWave != null && CurrentWave.HasEnv(env);
    }

    /// <summary>当前关卡的第一波配置，用于开场按第一波锁定环境（无配置时返回 null）</summary>
    public LevelItem GetFirstWave()
    {
        if (levelData == null) return null;

        List<LevelItem> waves = levelData.levelDataList.FindAll(r => r.id == currentModeId && r.levelId == currentLevelId);
        if (waves.Count == 0) return null;

        waves.Sort((a, b) =>
            a.progressId != b.progressId
                ? a.progressId.CompareTo(b.progressId)
                : a.id.CompareTo(b.id));
        return waves[0];
    }

    /// <summary>
    /// 选关界面接口：切换当前关卡（模式 id + 关卡 id），在 GameManager.GameReallyStart()/StartSpawn() 之前调用。
    /// 例：冒险模式第二关 => SetLevel(1, 2)；挑战模式第一关 => SetLevel(2, 1)
    /// </summary>
    public void SetLevel(int modeId, int levelId)
    {
        currentModeId = modeId;
        currentLevelId = levelId;
    }

    // 胜利判定：在 SpawnAllWaves 里等最后一波僵尸死光后主动调 GameEndWin（不再轮询查询）

    public void StartSpawn()
    {
        // 防止重复调用：ZombieManager.Start 与 GameManager.OnPrepreUIComplete 双入口，只允许一次
        if (spawnState == SpawnState.Spawning) return;

        spawnState = SpawnState.Spawning;

        StartCoroutine(SpawnAllWaves());
    }

    // 主流程：按 Excel 中当前关卡（levelId）的波次顺序逐波执行
    IEnumerator SpawnAllWaves()
    {
        if (levelData == null)
        {
            Debug.LogError("[ZombieManager] 未找到 levelData，请在 Inspector 挂载 Assets/Resources/Level.asset");
            yield break;
        }

        // 筛选当前关卡（模式 + 关卡）的波次，按 progressId 排序（再按 id 兜底）
        List<LevelItem> waves = levelData.levelDataList.FindAll(r => r.id == currentModeId && r.levelId == currentLevelId);
        if (waves.Count == 0)
        {
            Debug.LogWarning($"[ZombieManager] 模式 {currentModeId} 第 {currentLevelId} 关没有波次配置");
            spawnState = SpawnState.End;
            yield break;
        }
        waves.Sort((a, b) =>
            a.progressId != b.progressId
                ? a.progressId.CompareTo(b.progressId)
                : a.id.CompareTo(b.id));

        yield return new WaitForSeconds(startDelay);

        for (int i = 0; i < waves.Count; i++)
        {
            yield return StartCoroutine(SpawnWave(waves[i], i + 1));

            // 除最后一波外，按 waveTime 间隔再开启下一波
            if (i < waves.Count - 1)
            {
                yield return new WaitForSeconds(waves[i].waveTime);
            }
        }

        spawnState = SpawnState.End;
        Debug.Log($"[ZombieManager] 关卡 {currentLevelId} 全部波次完成");

        // 最后一波（progressId 最大）僵尸死光后 -> 直接显示胜利界面
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameEndWin();
        }
    }

    // 执行单波：按生成数量与质量的逻辑生成僵尸（僵尸死光才继续）
    IEnumerator SpawnWave(LevelItem row, int waveNumber)
    {
        Debug.Log($"[ZombieManager] 第 {waveNumber} 波开始生成");

        // 记录当前波配置并通知：GameManager 据此按波切换环境
        CurrentWave = row;
        OnWaveStart?.Invoke(row);

        // 构建允许生成的 prefab 集合（zombieType 为空 => null 表示不限制）
        HashSet<GameObject> allowedPrefabs = BuildAllowedPrefabs(ParseTypes(row.zombieType));

        int aliveCount = 0;   // 本波已经生成且还活着的僵尸数量
        CurrentWaveTotalCount = 0; // 本波生成总数，UIManager 计算当前波进度用
        int remaining = row.bornQuality;
        while (remaining > 0)
        {
            // 随机选一个质量等级（1~maxLevel，且不超过剩余质量）；
            // 若该等级没有可生成僵尸，自动降级到第一个有候选的低等级，避免整波因抽到高等级而终止
            int level = PickSpawnLevel(row.maxLevel, remaining, l => HasCandidates(l, allowedPrefabs));
            if (level <= 0)
            {
                Debug.LogWarning($"[ZombieManager] 波次（zombieType={row.zombieType}）无可生成僵尸，终止本波生成");
                break;
            }

            List<GameObject> candidates = GetCandidates(level, allowedPrefabs);

            GameObject zombieObj = SpawnZombieWithConfig(candidates[Random.Range(0, candidates.Count)], row);
            if (zombieObj != null)
            {
                Zombie zombie = zombieObj.GetComponent<Zombie>();
                if (zombie != null)
                {
                    aliveCount++;
                    CurrentWaveTotalCount++;
                    // 该僵尸死亡时计数减一并发布「僵尸死亡」事件（UIManager 订阅驱动进度条）
                    zombie.OnDied += (zombieArg) =>
                    {
                        aliveCount--;
                        OnWaveZombieDied?.Invoke(row, aliveCount);
                    };
                }
            }
            remaining -= level;

            yield return new WaitForSeconds(row.createTime);
        }

        // 门控：等本波所有僵尸死亡后再进入下一波
        while (aliveCount > 0)
        {
            yield return null;
        }
        Debug.Log($"[ZombieManager] 第 {waveNumber} 波僵尸全部消灭");
    }

    // 取指定质量等级经类型过滤后的候选僵尸列表（池为空或无匹配返回 null）
    private List<GameObject> GetCandidates(int level, HashSet<GameObject> allowedPrefabs)
    {
        List<GameObject> pool = GetLevelList(level);
        if (pool == null || pool.Count == 0) return null;

        return allowedPrefabs == null
            ? pool
            : pool.FindAll(p => allowedPrefabs.Contains(p));
    }

    // 指定质量等级是否至少有一个可生成的僵尸
    private bool HasCandidates(int level, HashSet<GameObject> allowedPrefabs)
    {
        List<GameObject> candidates = GetCandidates(level, allowedPrefabs);
        return candidates != null && candidates.Count > 0;
    }

    /// <summary>
    /// 随机抽一个可生成的质量等级（1~min(maxLevel, remaining)）。
    /// 若抽到的等级无候选僵尸，则降级到第一个有候选的低等级；全部无候选时返回 0。
    /// </summary>
    private static int PickSpawnLevel(int maxLevel, int remaining, System.Func<int, bool> hasCandidates)
    {
        int maxPickLevel = Mathf.Min(maxLevel, remaining);
        if (maxPickLevel < 1) return 0;

        int level = Random.Range(1, maxPickLevel + 1);
        if (hasCandidates(level)) return level;

        // 降级：从 level-1 向下找第一个有候选的等级
        for (int l = level - 1; l >= 1; l--)
        {
            if (hasCandidates(l)) return l;
        }
        return 0;
    }

    // 解析 zombieType 逗号分隔的类型字符串 -> List<int>（兼容全角逗号 "0，1"）。
    // 返回 null 表示不限制类型：zombieType 为空，或列出了全部 12 种类型（0~11）。
    private List<int> ParseTypes(string zombieType)
    {
        if (string.IsNullOrWhiteSpace(zombieType)) return null;

        List<int> result = new List<int>();
        string[] parts = zombieType.Replace('，', ',').Split(',');
        foreach (string part in parts)
        {
            if (int.TryParse(part.Trim(), out int v)
                && v >= 0 && v < ZombieTypeCount
                && !result.Contains(v))
            {
                result.Add(v);
            }
        }

        // 0~11 全部列出（如 "0,1,2,3,4,5,6,7,8,9,10,11"）=> 等价于不限制
        if (result.Count >= ZombieTypeCount) return null;
        return result;
    }

    // 按允许类型构建 prefab 集合（null 或空列表 => 返回 null，表示不限制）
    private HashSet<GameObject> BuildAllowedPrefabs(List<int> allowedTypes)
    {
        if (allowedTypes == null || allowedTypes.Count == 0) return null;

        HashSet<GameObject> result = new HashSet<GameObject>();
        foreach (ZombieTypeEntry entry in typePrefabs)
        {
            if (allowedTypes.Contains(entry.typeId))
            {
                foreach (GameObject prefab in entry.prefabs)
                {
                    if (prefab != null) result.Add(prefab);
                }
            }
        }
        return result;
    }

    // 生成单个僵尸（指定位置/质量），并按沙暴环境配置标记
    private GameObject SpawnZombieWithConfig(GameObject prefab, LevelItem row)
    {
        int index = row.bornPos > 0
            ? Mathf.Clamp(row.bornPos - 1, 0, spawnPointList.Length - 1)
            : Random.Range(0, spawnPointList.Length);

        GameObject zombieObj = SpawnSpecificZombie(prefab, index);

        // 若沙暴环境（envCount 含 1），则标记为沙暴模式
        if (row.HasEnv(1) && zombieObj != null)
        {
            NewZombie newZombie = zombieObj.GetComponent<NewZombie>();
            if (newZombie != null)
            {
                newZombie.isStormMode = true;
                newZombie.stormSpeed = 5.0f;
                newZombie.stormTargetX = 2.5f;
            }
        }
        return zombieObj;
    }

    /// <summary>
    /// 临时生成一批僵尸（供外部事件/技能调用）
    /// </summary>
    public void SpawnWaveByQuality(int totalQuality, int maxLevel)
    {
        StartCoroutine(SpawnWaveByQualityRoutine(totalQuality, maxLevel));
    }

    private IEnumerator SpawnWaveByQualityRoutine(int totalQuality, int maxLevel)
    {
        maxLevel = Mathf.Clamp(maxLevel, 1, 5);
        int remaining = totalQuality;

        while (remaining > 0)
        {
            int maxPickLevel = Mathf.Min(maxLevel, remaining);
            int level = Random.Range(1, maxPickLevel + 1);

            List<GameObject> pool = GetLevelList(level);
            if (pool == null || pool.Count == 0)
            {
                Debug.LogWarning($"[ZombieManager] 质量等级 {level} 僵尸池为空，无法生成僵尸");
                break;
            }

            SpawnSpecificZombie(pool[Random.Range(0, pool.Count)]);
            remaining -= level;

            yield return new WaitForSeconds(Random.Range(ADHOC_SPAWN_MIN, ADHOC_SPAWN_MAX));
        }

        Debug.Log($"[ZombieManager] 生成 {totalQuality} 质量僵尸，等级为 {maxLevel}");
    }

    // 指定生成某一波僵尸（其他系统也可调用，index < 0 时随机出生点）
    public GameObject SpawnSpecificZombie(GameObject prefab, int index = -1)
    {
        if (prefab == null)
        {
            Debug.LogWarning("[ZombieManager] 试图生成空 Prefab！");
            return null;
        }

        if (index < 0) index = Random.Range(0, spawnPointList.Length);
        Transform spawnPoint = spawnPointList[index];

        GameObject zombieObj = Instantiate(prefab, spawnPoint.position, Quaternion.identity);

        AssignRow(zombieObj, index);

        // 只同步僵尸 prefab 本身的 Renderer（不操作子物体）
        Renderer spawnRenderer = spawnPoint.GetComponentInChildren<Renderer>();
        if (spawnRenderer != null)
        {
            string targetLayerName = spawnRenderer.sortingLayerName;
            int targetOrder = spawnRenderer.sortingOrder;

            Renderer zombieRenderer = zombieObj.GetComponent<Renderer>();
            if (zombieRenderer != null)
            {
                zombieRenderer.sortingLayerName = targetLayerName;
                zombieRenderer.sortingOrder = targetOrder + 1; // 让选中的僵尸排前
            }
        }
        else
        {
            Debug.LogWarning($"[ZombieManager] spawnPointList[{index}] 无 Renderer，无法同步 Sorting Layer");
        }

        return zombieObj;
    }

    // 行号赋值（统一处理）
    private void AssignRow(GameObject zombieObj, int index)
    {
        int row = 5 - index;

        Zombie baseZombie = zombieObj.GetComponent<Zombie>();
        if (baseZombie != null) baseZombie.pos_row = row;

        // 地道僵尸额外设置（复用父类逻辑更稳）
        DidaoZombie didao = zombieObj.GetComponent<DidaoZombie>();
        if (didao != null) didao.pos_row = row;
    }

    // 大波UI准备回调（预留：波数已准备完毕，可添加更多逻辑）
    private void OnBigWaveUIReady(int wave)
    {
        Debug.Log($"第 {wave} 波 UI 已准备完毕（可添加更多逻辑）");
    }

    private void OnDestroy()
    {
        if (progressBar != null)
        {
            progressBar.OnBigWaveTriggered -= OnBigWaveUIReady;
        }
    }

    public void PlayDrum() // 也可以改名 CastDrumSkill
    {
        Debug.Log("当前僵尸数量: " + zombieList.Count);

        // 直接扫寻当前场景里所有带 Zombie 脚本的对象
        Zombie[] allZombiesInScene = FindObjectsByType<Zombie>(FindObjectsSortMode.None);

        Debug.Log($"Manager: 扫描到场上 {allZombiesInScene.Length} 个僵尸");

        // 场上没有僵尸则直接跳过
        if (allZombiesInScene.Length == 0) return;

        // 僵尸数组转为 List（方便随机取用与移除候选）
        List<Zombie> candidates = new List<Zombie>(allZombiesInScene);

        // 确定取用数量（最多3只，不超过当前场上数量）
        int countToPick = Mathf.Min(3, candidates.Count);

        for (int i = 0; i < countToPick; i++)
        {
            // 随机一个下标
            int randomIndex = Random.Range(0, candidates.Count);

            // 取用僵尸
            Zombie selectedZombie = candidates[randomIndex];

            if (selectedZombie != null)
            {
                // 施加加速
                selectedZombie.SpeedBuff(3.0f, 1.5f);
                // 打印信息
                Debug.Log($"Manager: 已选中僵尸 {selectedZombie.name} 施加加速");
            }

            // 从候选列表中移除，防止重复选中同一只
            candidates.RemoveAt(randomIndex);
        }
    }

    public void SpawnStormZombies(int count)
    {
        StartCoroutine(SpawnStormZombiesRoutine(count));
    }

    IEnumerator SpawnStormZombiesRoutine(int count)
    {
        Debug.Log($"[ZombieManager] 开始生成 {count} 只沙暴突围僵尸");

        for (int i = 0; i < count; i++)
        {
            // 1. 随机行
            int rowIndex = Random.Range(0, spawnPointList.Length);
            Transform spawnPoint = spawnPointList[rowIndex];

            // 2. 生成僵尸（需 zombiePrefab 上挂载 NewZombie 脚本）
            GameObject zObj = Instantiate(zombiePrefab, spawnPoint.position, Quaternion.identity);

            // 3. 设置层级与行号
            AssignRow(zObj, rowIndex);

            // 4. 设置沙暴模式
            NewZombie newZombie = zObj.GetComponent<NewZombie>();
            if (newZombie != null)
            {
                newZombie.isStormMode = true; // 沙暴狗狗模式
                newZombie.stormSpeed = 5.0f;  // 奔跑速度
                newZombie.stormTargetX = 2.5f; // 冲击目标 X
            }
            else
            {
                Debug.LogError("生成的僵尸 Prefab 上没有 NewZombie 脚本！");
            }

            // 5. 稍微错开一下生成时间，避免全部一起出现
            yield return new WaitForSeconds(0.2f);
        }
    }
}

/// <summary>僵尸类型 -> prefab 映射（在 ZombieManager 面板拖拽配置）</summary>
[System.Serializable]
public class ZombieTypeEntry
{
    public int typeId;                                           // 0~11
    public List<GameObject> prefabs = new List<GameObject>();    // 0=默认，可动僵尸
}
