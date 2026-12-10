using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// ============================================================
// 点击版种植卡片（原 Card.cs 的替换版本，非共存版本）
// 挂载该脚本时请移除预制件上的 Card.cs 组件，二者互斥。
//
// 玩法逻辑与原拖拽版保持一致：
//   - 冷却计时、进度条、压黑（冷却中/阳光不足）状态更新
//   - 种植判定：Ground 层射线命中 Cell 且 Cell.AddPlant 允许种植
//   - 种植成功后：扣阳光、重置冷却、激活植物
//
// 交互方式（区别仅在"如何落子"）：
//   1. 点击卡片（冷却结束 且 阳光足够）-> 生成植物 prefab 跟随鼠标
//   2. 鼠标下一次点击：
//      - 点在可种植的格子上 -> 种植成功（Cell.AddPlant、扣阳光、重置冷却）
//      - 点在其他地方  -> 取消种植（销毁跟随植物，卡片无消耗）
// ============================================================
public class ClickPlantCard : MonoBehaviour
{
    // 与 Card.cs 同名的 Inspector 配置字段，替换后直接复用原预制件上的配置
    public GameObject objectPrefab;  // 卡片对应的植物预制件
    public float waitTime;           // 冷却时间
    public int useSun;               // 阳光消耗

    [Header("紫卡升级")]
    public bool isPurpleCard = false;                    // 是否紫卡（需种植在目标植物身上）
    public GameObject purpleTargetPrefab; // 目标植物预制体（如 Peashooter prefab）

    [Header("选卡阶段（由选卡面板 ChooseCardPenel 设置）")]
    public bool selectMode = false;                      // 选卡面板中：点击卡片触发 onSelected 而非种植
    public System.Action<ClickPlantCard> onSelected;     // 选中回调（选卡面板注入）
    public Transform originSlot;                         // 在选卡面板中的原位置（取消选择时返回）

    [Header("卡池信息（由选卡面板填写）")]
    public PlantInfoEntry plantInfo;                     // 对应卡池条目，用于信息展示

    [Header("初始状态")]
    public bool 初始满cd; // 勾选后开局冷却即为满（可立即种植），种植后正常进入冷却

    private GameObject curPlant;     // 当前跟随鼠标的植物
    private int plantFrame;          // 生成植物时的帧，避免"生成即种植"同帧冲突

    // ---- 冷却与压黑状态（复刻自原 Card.cs）----
    private GameObject darkBg;
    private GameObject progressBar;
    private float timer;
    private bool hasStart;

    // ---- 紫卡模式状态（移植自 HandManager）----
    private bool isPurpleMode = false;
    private List<Plant> flashingPlants = new List<Plant>();
    private Coroutine flashHintCoroutine;

    // ---- 游戏状态 ----
    private bool gameStarted = false;         // 游戏是否正式开始（GameReallyStart 后为 true）
    private bool cooldownInitialized = false; // 冷却是否已初始化（只初始化一次）

    // 复用对象，避免每次点击产生 GC
    private PointerEventData pointerEventData;
    private List<RaycastResult> raycastResults = new List<RaycastResult>();

    void Start()
    {
        darkBg = transform.Find("black").gameObject;
        progressBar = transform.Find("progress").gameObject;
        darkBg.SetActive(false);
        progressBar.SetActive(false);

        // 选卡阶段不计算冷却：等 GameReallyStart() 后才初始化冷却
        timer = 0;

        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.gameStarted)
                OnGameReallyStart(); // 防御：场景已有开始标记
            else
                GameManager.Instance.OnGameStart += OnGameReallyStart;
        }
    }

    // 游戏正式开始（GameManager.GameReallyStart 触发）：开始计算冷却、允许种植
    public void OnGameReallyStart()
    {
        gameStarted = true;
        selectMode = false;   // 退出选卡模式，正式进入种植
        onSelected = null;
        if (!cooldownInitialized)
        {
            cooldownInitialized = true;
            // timer 语义 = 剩余冷却时间：默认开局完整冷却（waitTime），
            // 勾选"初始满cd"则剩余 0（开局即可种植），种植后重新进入冷却
            timer = 初始满cd ? 0 : waitTime;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStart -= OnGameReallyStart;
        }
    }

    void Update()
    {
        // 游戏未开始（选卡阶段）：不计算冷却、不能种植，只响应选卡点击
        if (!gameStarted)
        {
            if (selectMode && Input.GetMouseButtonDown(0) && IsPointerOnCard())
            {
                onSelected?.Invoke(this);
            }
            return;
        }

        // 复刻原 Card.cs 的冷却 / 压黑状态更新
        UpdateCardState();

        // 紫卡模式：预览跟随鼠标 + 点击目标植物替换
        if (isPurpleMode)
        {
            if (curPlant != null)
                curPlant.transform.position = TranslateScreenToWorld(Input.mousePosition);

            // 右键取消紫卡模式（阳光未扣，无需退款）
            if (Input.GetMouseButtonDown(1))
            {
                CancelPurpleMode();
                return;
            }

            if (Input.GetMouseButtonDown(0) && Time.frameCount != plantFrame)
            {
                TryReplaceOnPlant();
            }
            return;
        }

        // 阶段一：当前没有跟随植物 -> 检测"点击卡片 -> 生成植物"
        if (curPlant == null)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOnCard() && IsCardReady())
            {
                if (isPurpleCard)
                    EnterPurpleMode();
                else
                    CreatePlantFollowMouse();
            }
            return;
        }

        // 阶段二：有跟随植物 -> 植物持续跟随鼠标
        curPlant.transform.position = TranslateScreenToWorld(Input.mousePosition);

        // 右键取消种植（阳光未扣，无需退款）
        if (Input.GetMouseButtonDown(1))
        {
            Destroy(curPlant);
            curPlant = null;
            return;
        }

        // 检测"下一次点击 -> 种植"（排除生成时的那一次点击）
        if (Input.GetMouseButtonDown(0) && Time.frameCount != plantFrame)
        {
            TryPlant();
        }
    }

    // ---- 复刻自原 Card.cs Update 的状态管理 ----
    private void UpdateCardState()
    {
        if (!hasStart)
        {
            hasStart = true;
            darkBg.SetActive(true);
            progressBar.SetActive(true);
        }
        timer -= Time.deltaTime;
        if (timer < 0) timer = 0;

        // 冷却进度条：fillAmount = 剩余冷却比例（1=刚种完，0=冷却完毕可种植）
        float per = Mathf.Clamp(timer / waitTime, 0, 1);
        progressBar.GetComponent<Image>().fillAmount = per;

        // 压黑：倒计时结束且阳光足够才解除
        if (progressBar.GetComponent<Image>().fillAmount == 0 && SunManager.Instane.SunPoint >= useSun)
        {
            darkBg.SetActive(false);
        }
        else
        {
            darkBg.SetActive(true);
        }
    }

    // 判断鼠标点击是否落在本卡片上（通过 EventSystem 射线，尊重 UI 层级，
    // 卡片子物体如 dark / progress 也算点击卡片）
    private bool IsPointerOnCard()
    {
        if (EventSystem.current == null)
            return false;
        if (pointerEventData == null)
        {
            pointerEventData = new PointerEventData(EventSystem.current);
        }
        pointerEventData.position = Input.mousePosition;
        raycastResults.Clear();
        EventSystem.current.RaycastAll(pointerEventData, raycastResults);
        foreach (RaycastResult result in raycastResults)
        {
            if (result.gameObject == gameObject || result.gameObject.transform.IsChildOf(transform))
                return true;
        }
        return false;
    }

    // 卡片可用：卡片未压黑（压黑 = 冷却中 或 阳光不足）
    private bool IsCardReady()
    {
        return !darkBg.activeSelf;
    }

    // 生成植物并跟随鼠标
    private void CreatePlantFollowMouse()
    {
        // 生成植物并跟随鼠标
        curPlant = Instantiate(objectPrefab);
        curPlant.transform.position = TranslateScreenToWorld(Input.mousePosition);
        plantFrame = Time.frameCount;
    }

    // 尝试种植到鼠标指向的格子（与 HandManager 相同的 Ground 层射线 + Cell.AddPlant）
    private void TryPlant()
    {
        Vector3 worldPos = TranslateScreenToWorld(Input.mousePosition);

        // 只检测 Ground 图层（忽略 PlantCollider 等）
        int groundLayerMask = 1 << LayerMask.NameToLayer("Ground");
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero, 0.1f, groundLayerMask);

        if (hit.collider != null)
        {
            Cell cell = hit.collider.GetComponent<Cell>();
            if (cell != null)
            {
                Plant plant = curPlant.GetComponent<Plant>();
                bool success = cell.AddPlant(plant);
                if (success)
                {
                    // 种植成功：扣阳光、重新进入完整冷却
                    SunManager.Instane.SubSun(useSun);
                    timer = waitTime;
                    curPlant = null;
                    return;
                }
            }
        }
        // 没有种到格子上或种植失败：取消种植
        Destroy(curPlant);
        curPlant = null;
    }

    // ========== 紫卡模式（移植自 HandManager）==========

    /// <summary>
    /// 进入紫卡模式：生成预览跟随鼠标，并让场上所有目标植物闪白提示
    /// </summary>
    private void EnterPurpleMode()
    {
        isPurpleMode = true;
        curPlant = Instantiate(objectPrefab);
        curPlant.transform.position = TranslateScreenToWorld(Input.mousePosition);
        plantFrame = Time.frameCount;
        Debug.Log($"[紫卡] 进入紫卡模式：objectPrefab={objectPrefab?.name}，目标={purpleTargetPrefab?.name}");

        // 找到场上所有目标植物并开始闪烁
        flashingPlants.Clear();
        Plant[] allPlants = FindObjectsOfType<Plant>();
        foreach (Plant p in allPlants)
        {
            // 用目标 prefab 上的 Plant 组件【精确类型】匹配（如 Peashooter）。
            // 不能用 IsInstanceOfType：ElectricPeaShooter 继承 Peashooter，会把跟随鼠标的
            // 预览植物自己也判为目标，点击时销毁自己、豌豆射手原封不动。
            // 同时排除预览植物自己（curPlant）。
            if (p != null && purpleTargetPrefab != null && p.gameObject != curPlant)
            {
                Plant template = purpleTargetPrefab.GetComponent<Plant>();
                if (template != null && template.GetType() == p.GetType())
                    flashingPlants.Add(p);
            }
        }

        Debug.Log($"[紫卡] 场上匹配到的目标植物数：{flashingPlants.Count}");
        if (flashingPlants.Count == 0)
        {
            Debug.LogWarning("场上没有可升级的目标植物！");
            CancelPurpleMode();
            return;
        }

        flashHintCoroutine = StartCoroutine(FlashHintLoop());
    }

    private IEnumerator FlashHintLoop()
    {
        while (true)
        {
            for (int i = flashingPlants.Count - 1; i >= 0; i--)
            {
                if (flashingPlants[i] == null)
                {
                    flashingPlants.RemoveAt(i);
                    continue;
                }
                flashingPlants[i].FlashHit();
            }

            if (flashingPlants.Count == 0)
                break;

            yield return new WaitForSeconds(0.5f);
        }

        // 目标植物全部消失：清理紫卡模式
        CancelPurpleMode();
    }

    /// <summary>
    /// 紫卡模式：点击目标植物进行替换
    /// </summary>
    private void TryReplaceOnPlant()
    {
        if (!isPurpleMode || curPlant == null) return;

        Vector3 mouseWorldPos = TranslateScreenToWorld(Input.mousePosition);

        // 从闪烁列表中找距离鼠标最近的植物
        Plant targetPlant = null;
        float closestDist = 0.8f; // 点击容差
        foreach (Plant p in flashingPlants)
        {
            if (p == null) continue;
            if (p.gameObject == curPlant) continue; // 防御：预览植物不当作替换目标
            float dist = Vector2.Distance(mouseWorldPos, p.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                targetPlant = p;
            }
        }

        if (targetPlant == null)
        {
            Debug.Log("[紫卡] 未命中目标植物（闪烁列表为空或点击距离过远），不做替换");
            return;
        }

        // 通过 Ground 层找到目标植物脚下的 Cell
        int groundLayerMask = 1 << LayerMask.NameToLayer("Ground");
        RaycastHit2D cellHit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, 0.1f, groundLayerMask);
        if (cellHit.collider == null)
        {
            Debug.Log("[紫卡] 未检测到脚下格子（Ground 射线未命中），不做替换");
            return;
        }

        Cell cell = cellHit.collider.GetComponent<Cell>();
        if (cell == null)
        {
            Debug.Log("[紫卡] 脚下物体没有 Cell 组件，不做替换");
            return;
        }

        // 销毁旧植物
        int index = cell.currentPlants.IndexOf(targetPlant);
        Destroy(targetPlant.gameObject);
        Debug.Log($"[紫卡] 已销毁旧植物：{targetPlant.name}（列表索引 {index}）");

        // 将跟随鼠标的 preview 正式种植下去
        Plant plant = curPlant.GetComponent<Plant>();
        plant.row = cell.row;
        plant.col = cell.col;
        plant.transform.position = cell.transform.position;
        plant.TransitionToEnable();
        Debug.Log($"[紫卡] 已种植新植物：{plant.GetType().Name}（{objectPrefab?.name}）");

        // 替换 Cell 中的引用
        if (index >= 0)
            cell.currentPlants[index] = plant;
        else
            cell.currentPlants.Add(plant);

        curPlant = null;

        // 清理紫卡状态
        ClearFlashing();
        isPurpleMode = false;

        // 扣阳光、重新进入完整冷却
        SunManager.Instane.SubSun(useSun);
        timer = waitTime;
        Debug.Log($"[紫卡] 替换完成，扣除阳光 {useSun}");
    }

    private void CancelPurpleMode()
    {
        ClearFlashing();
        isPurpleMode = false;

        if (curPlant != null)
        {
            Destroy(curPlant);
            curPlant = null;
        }
    }

    private void ClearFlashing()
    {
        if (flashHintCoroutine != null)
        {
            StopCoroutine(flashHintCoroutine);
            flashHintCoroutine = null;
        }
        flashingPlants.Clear();
    }

    // 与原 Card.cs 相同的屏幕坐标转世界坐标
    public static Vector3 TranslateScreenToWorld(Vector3 position)
    {
        Vector3 cameraTranslatePos = Camera.main.ScreenToWorldPoint(position);
        return new Vector3(cameraTranslatePos.x, cameraTranslatePos.y, 0);
    }
}
