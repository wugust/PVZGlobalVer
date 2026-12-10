using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    public static HandManager Instance { get; private set; }
    // Start is called before the first frame update

    private Plant currentPlant;
    private card currentCard;// 记录当前拿在手里的卡牌，用于右键取消时返还

    // 紫卡相关
    private bool isPurpleMode = false;
    private GameObject purpleTargetPrefab; // 紫卡目标植物预制体（如 Peashooter prefab）
    private List<Plant> flashingPlants = new List<Plant>();
    private Coroutine flashHintCoroutine;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        FollowCursor();

        // 紫卡模式右键取消
        if (isPurpleMode && Input.GetMouseButtonDown(1))
        {
            CancelPurpleMode();
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            // 如果是刚刚捡起卡片的这一帧，我们跳过种植逻辑
            if (isIgnoreThisFrameClick)
            {
                isIgnoreThisFrameClick = false;
                return;
            }

            if (isPurpleMode)
                TryReplaceOnPlant();
            else
                TryPlantOnCell();
        }
    }

    public bool LastPlantWasSpecial { get; private set; }

    // ========== 普通种植 ==========

    public bool AddPlant(card sourceCard)
    {
        if (currentPlant != null) return false;

        if (sourceCard.objectPrefab == null)
        {
            print("要种植的植物不存在"); return false;
        }

        currentPlant = GameObject.Instantiate(sourceCard.objectPrefab).GetComponent<Plant>();
        currentCard = sourceCard;
        return true;
    }

    // ========== 紫卡种植 ==========

    /// <summary>
    /// 拾起紫卡：生成预览 prefab 跟随鼠标，并闪烁场上目标植物
    /// </summary>
    public bool AddPurplePlant(card sourceCard)
    {
        if (currentPlant != null || isPurpleMode) return false;

        isPurpleMode = true;
        purpleTargetPrefab = sourceCard.purpleTargetPrefab;
        currentCard = sourceCard;

        // 生成紫卡植物 prefab 跟随鼠标
        if (sourceCard.objectPrefab == null)
        {
            Debug.LogError("紫卡植物 prefab 不存在！");
            CancelPurpleMode();
            return false;
        }
        currentPlant = Instantiate(sourceCard.objectPrefab).GetComponent<Plant>();
        isIgnoreThisFrameClick = true;

        // 找到场上所有目标植物并开始闪烁
        flashingPlants.Clear();
        Plant[] allPlants = FindObjectsOfType<Plant>();
        foreach (Plant p in allPlants)
        {
            // 用目标 prefab 上的 Plant 组件【精确类型】匹配（如 Peashooter）。
            // 不能用 IsInstanceOfType：ElectricPeaShooter 继承 Peashooter，会把跟随鼠标的
            // 预览植物自己也判为目标，点击时销毁自己、豌豆射手原封不动。
            // 同时排除预览植物自己（currentPlant）。
            if (p != null && purpleTargetPrefab != null && p.gameObject != currentPlant.gameObject)
            {
                Plant template = purpleTargetPrefab.GetComponent<Plant>();
                if (template != null && template.GetType() == p.GetType())
                    flashingPlants.Add(p);
            }
        }

        if (flashingPlants.Count == 0)
        {
            Debug.LogWarning("场上没有可升级的目标植物！");
            Destroy(currentPlant.gameObject);
            currentPlant = null;
            CancelPurpleMode();
            return false;
        }

        flashHintCoroutine = StartCoroutine(FlashHintLoop());
        return true;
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

        // 目标植物全部消失：清理紫卡模式，防止 isPurpleMode/currentPlant 残留导致后续点卡失效
        CancelPurpleMode();
    }

    /// <summary>
    /// 紫卡模式：点击目标植物进行替换（用 flashingPlants 列表检测，不依赖 collider）
    /// </summary>
    private void TryReplaceOnPlant()
    {
        if (!isPurpleMode) return;

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        // 从闪烁列表中找距离鼠标最近的植物
        Plant targetPlant = null;
        float closestDist = 0.8f; // 点击容差
        foreach (Plant p in flashingPlants)
        {
            if (p == null) continue;
            if (p.gameObject == currentPlant.gameObject) continue; // 防御：预览植物不当作替换目标
            float dist = Vector2.Distance(mouseWorldPos, p.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                targetPlant = p;
            }
        }

        if (targetPlant == null) return;

        // 通过 Ground 层找到目标植物脚下的 Cell
        int groundLayerMask = 1 << LayerMask.NameToLayer("Ground");
        RaycastHit2D cellHit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, 0.1f, groundLayerMask);
        if (cellHit.collider == null) return;

        Cell cell = cellHit.collider.GetComponent<Cell>();
        if (cell == null) return;

        // 销毁旧植物
        int index = cell.currentPlants.IndexOf(targetPlant);
        Destroy(targetPlant.gameObject);

        // 将跟随鼠标的 preview 正式种植下去
        currentPlant.row = cell.row;
        currentPlant.col = cell.col;
        currentPlant.transform.position = cell.transform.position;
        currentPlant.TransitionToEnable();

        // 替换 Cell 中的引用
        if (index >= 0)
            cell.currentPlants[index] = currentPlant;
        else
            cell.currentPlants.Add(currentPlant);

        currentPlant = null;

        // 清理紫卡状态
        ClearFlashing();
        isPurpleMode = false;
        currentCard = null;

        AudioManager.Instance.PlayClip(Config.plant);
        Debug.Log($"[紫卡] 已将 {purpleTargetPrefab.name} 升级完毕");
    }

    private void CancelPurpleMode()
    {
        ClearFlashing();
        isPurpleMode = false;

        if (currentPlant != null)
        {
            Destroy(currentPlant.gameObject);
            currentPlant = null;
        }

        if (currentCard != null)
        {
            currentCard.Refund();
            currentCard = null;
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

    // ========== 通用逻辑 ==========

    void FollowCursor()
    {
        if (currentPlant == null) return;

        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPosition.z = 0;
        currentPlant.transform.position = mouseWorldPosition;

        if (Input.GetMouseButtonDown(1))
        {
            if (currentPlant != null)
            {
                Destroy(currentPlant.gameObject);
                currentPlant = null;

                if (currentCard != null)
                {
                    currentCard.Refund();
                    currentCard = null;
                }
            }
        }
    }

    private void TryPlantOnCell()
    {
        if (currentPlant == null) return;

        // 获取鼠标世界坐标
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        // 只检测 Ground 图层（忽略 PlantCollider 等）
        int groundLayerMask = 1 << LayerMask.NameToLayer("Ground");

        // 执行 2D Raycast（距离用 0 或小值即可，因为是点检测）
        RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, 0.1f, groundLayerMask);

        if (hit.collider != null)
        {
            Cell cell = hit.collider.GetComponent<Cell>();
            if (cell != null)
            {
                Debug.Log($"点击到 Cell: 行{cell.row} 列{cell.col}");
                bool success = cell.AddPlant(currentPlant);

                if (success)
                {
                    Debug.Log("种植成功！");
                    currentPlant = null;
                    currentCard = null;
                    AudioManager.Instance.PlayClip(Config.plant);
                }
                else
                {
                    Debug.Log("种植失败：该格子已有植物或不可种植");
                }
            }
        }
    }

    public bool AddPlantFromLoot(GameObject plantPrefab)
    {
        if (currentPlant != null) return false;
        if (plantPrefab == null) return false;

        currentPlant = Instantiate(plantPrefab).GetComponent<Plant>();
        currentCard = null; // 掉落卡片没有 UI 关联

        // 关键：标记这一帧的点击无效，不准种植
        isIgnoreThisFrameClick = true;

        // 强制执行一次位置更新，避免第一帧在原点闪烁
        FollowCursor();

        return true;
    }


    // 在 HandManager.cs 类中添加/修改

    // 增加一个标记位，防止拾取卡片的那一帧直接把植物给种了
    private bool isIgnoreThisFrameClick = false;

    

    
}
