using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int viewTime = 4;
    private bool isEnd = false;
    public static GameManager Instance { get; private set; }
    public PrepareUI pUI;
    public CardListUI cardListUI;
    public FailUI fUI;
    public HugewaveUI hugewaveUI;
    public LastwaveUI lastwaveUI;
    public WinUI winUI;
    public ZombieManager zbMa;

    public PlantInfo plantInfo;          // 植物卡池（卡池面板的数据源）
    public ChooseCardPenel chooseCardPenel; // 选卡面板（选卡阶段显示）

    [Header("环境系统（按当前关卡 envCount 配置调用，不含对应数字时不调用）")]
    public SandStormManager sandStormManager;     // 风沙环境（envCount 含 1）
    public HarvestRainManager harvestRainManager; // 丰收雨环境（envCount 含 3）
    public GameObject furnacePrefab;              // 高炉环境（envCount 含 2），Prefab 主体（脚本 Furnace）
    public Transform furnaceSpawnParent;          // 高炉生成父节点（地面层或 UI 层，由你决定，可不填）

    private bool isGameEnd = false;
    private Vector3 originCameraPos;   // 镜头初始位置（后半段返回用）

    public event Action OnPrepareComplete;
    public event Action OnGameStart;                       // 游戏正式开始通知（卡片据此开始计算冷却/允许种植）
    public bool gameStarted { get; private set; } = false; // 是否已正式开始（GameReallyStart 后为 true）

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        instance = this;
        if (Camera.main == null)
        {
            Debug.LogError("场景中没有带 MainCamera 标签的摄像机！");
            return;
        }
        // 环境按当前关卡初始化：包含的环境管理器+粒子开启，不包含的保持关闭
        InitEnvironmentByLevel();
        GameStart();
    }
    void GameStart()
    {
        originCameraPos = Camera.main.transform.position;
        Vector3 targetPosition = new Vector3(5.5f, originCameraPos.y, -10);  // 右侧展示位置

        // 前半段：镜头向右移动到展示位置，到位后进入选卡阶段
        Camera.main.transform.DOMove(targetPosition, viewTime / 2f)
            .SetEase(Ease.Linear)
            .OnComplete(OnShowComplete);
    }

    public void GameEnd()
    {
        if (isEnd == true) return;
        isEnd = true;
    }

    // 镜头展示到位 -> 打开选卡面板开始选卡
    void OnShowComplete()
    {
        if (chooseCardPenel != null)
        {
            chooseCardPenel.gameObject.SetActive(true);
            chooseCardPenel.InitCards();
        }
    }

    // 选卡完成（选卡面板下方按钮触发，已在场景配置好）
    public void GameReallyStart()
    {
        if (chooseCardPenel != null)
        {
            chooseCardPenel.gameObject.SetActive(false);
        }

        // 后半段：镜头返回原位，到位后显示 PrepareUI
        Camera.main.transform.DOMove(originCameraPos, viewTime / 2f)
            .SetEase(Ease.Linear)
            .OnComplete(() => pUI.Show(OnPrepreUIComplete));
    }

    // PrepareUI 播放完毕后，才开始正式的游戏逻辑
    void OnPrepreUIComplete()
    {
        // 先通知卡片等：游戏正式开始，开始计算冷却/允许种植
        gameStarted = true;
        OnGameStart?.Invoke();

        // 环境已在 Start 阶段（InitEnvironmentByLevel）按当前关卡初始化：
        // 关卡包含的环境管理器+粒子开启，不包含的保持关闭，之后每波按 envCount 切换
        // （不再在这里重复初始化，避免重复订阅）

        // 开始自动生成阳光、僵尸生成、卡片栏滑出、BGM
        SunManager.Instane.StartProduce();

        // 初始化进度面板（计算各波区间、进度归零），随后才开始生成第一波
        if (UIManager.instance != null)
        {
            UIManager.instance.InitProgressPanel();
        }
        ZombieManager.Instance.StartSpawn();
        cardListUI.ShowCardList();
        AudioManager.Instance.PlayBgm(Config.bgmDay);

        // 触发通知，订阅者开始工作
        OnPrepareComplete?.Invoke();
    }

    private bool furnaceSpawned = false; // 高炉是否已生成（首次出现 env2 的波次才生成，之后保持）

    // 按当前关卡初始化环境：先全部锁定，再按第一波启用
    private void InitEnvironmentByLevel()
    {
        furnaceSpawned = false;

        // 兜底：未在 Inspector 拖引用时自动查找，避免引用为空导致环境永远无法切换
        if (sandStormManager == null) sandStormManager = FindObjectOfType<SandStormManager>();
        if (harvestRainManager == null) harvestRainManager = FindObjectOfType<HarvestRainManager>();

        // 先全部锁定（关闭管理器+停止粒子），再按第一波启用对应环境，
        // 防止场景里默认激活的环境物体一加载就播放
        if (sandStormManager != null) sandStormManager.SetEnvironmentState(false);
        if (harvestRainManager != null) harvestRainManager.SetEnvironmentState(false);

        if (ZombieManager.Instance != null)
        {
            // 订阅每波开始回调，按波次切换环境
            ZombieManager.Instance.OnWaveStart += ApplyWaveEnvironment;

            LevelItem first = ZombieManager.Instance.GetFirstWave();
            if (first != null)
            {
                ApplyWaveEnvironment(first);
            }
            else
            {
                Debug.LogWarning("[GameManager] 未找到当前关卡的第一波配置，环境保持全部锁定");
            }
        }
    }

    // 每波开始按该波 envCount 切换环境（如第11关前10波只含高炉 env2，后10波才出现风沙 env1）
    private void ApplyWaveEnvironment(LevelItem row)
    {
        // 配置缺失时锁定全部环境
        if (row == null)
        {
            if (sandStormManager != null) sandStormManager.SetEnvironmentState(false);
            if (harvestRainManager != null) harvestRainManager.SetEnvironmentState(false);
            return;
        }

        bool hasSand = row.HasEnv(1);    // 风沙
        bool hasFurnace = row.HasEnv(2); // 高炉
        bool hasRain = row.HasEnv(3);    // 丰收雨

        // 风沙环境：包含则开启管理器并播放粒子，不包含则关闭并 Stop
        if (sandStormManager != null)
        {
            sandStormManager.SetEnvironmentState(hasSand);
        }

        // 丰收雨环境：同上
        if (harvestRainManager != null)
        {
            harvestRainManager.SetEnvironmentState(hasRain);
        }

        // 高炉环境：首次出现 env2 的波次才生成，之后保持不重复生成
        if (hasFurnace && !furnaceSpawned && furnacePrefab != null)
        {
            if (furnaceSpawnParent != null)
                Instantiate(furnacePrefab, furnaceSpawnParent);
            else
                Instantiate(furnacePrefab);
            furnaceSpawned = true;
        }

        Debug.Log($"[GameManager] 波次环境 -> 风沙={hasSand} 高炉={hasFurnace} 丰收雨={hasRain}");
    }

    private void OnDestroy()
    {
        if (ZombieManager.Instance != null)
        {
            ZombieManager.Instance.OnWaveStart -= ApplyWaveEnvironment;
        }
    }

    public void GameEndFail()
    {
        GameEnd();

        fUI.Show();
        cardListUI.DisableCardList();
        SunManager.Instane.StopProduce();
    }
    public void GameEndWin()
    {
        GameEnd();
        cardListUI.DisableCardList();
        SunManager.Instane.StopProduce();

        // 通关存档：按当前模式记录已通关关卡（决定后续解锁的植物种子包）
        if (ZombieManager.Instance != null)
        {
            SaveManager.Instance.RecordModeWin(ZombieManager.Instance.currentModeId, ZombieManager.Instance.currentLevelId);
        }

        if (winUI != null)
        {
            winUI.Show();   // 显示胜利界面（抛物线 + 放大，点击进入下一关）
        }
        AudioManager.Instance.PlayClip(Config.win);
    }


    //>>>>>>>>>>>>小写 instance：兼容旧脚本调用 GameManager.instance<<<<<<<<<<<<<<<<

    public static GameManager instance;


}
