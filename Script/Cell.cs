using System.Collections.Generic;
using UnityEngine;

public enum SandStage
{
    None = 0,
    Stage1 = 1,
    Stage2 = 2,
    Stage3 = 3,
    Stage4 = 4 // 完全沙化
}

public class Cell : MonoBehaviour
{
    public int row;
    public int col; // 沙化扩散需要，种植时也会赋值
    public Plant currentPlant;

    // 修改：支持多植物共存
    public List<Plant> currentPlants = new List<Plant>();

    // 检查当前格子的植物类型
    public bool hasNormal = false;     // 是否已有普通植物
    public bool hasWildBeans = false;  // 是否已有野大豆

    [Header("沙化相关")]
    public SpriteRenderer sandRenderer; // 沙化层的 SpriteRenderer，显示沙化程度
    public Sprite[] sandSprites;        // 沙化层拖 4 张图，阶段1, 2, 3, 4
    public SandStage currentSandStage = SandStage.None;

    private void Update()
    {
        // 每帧重新统计标志位
        hasWildBeans = false;
        hasNormal = false;

        // 遍历 currentPlants 重新统计植物类型
        for (int i = currentPlants.Count - 1; i >= 0; i--)
        {
            Plant plant = currentPlants[i];

            // 植物是否已经销毁
            if (plant == null)
            {
                currentPlants.RemoveAt(i); // 从列表中移除已销毁的植物
                continue;
            }

            if (plant is WildBeans)
            {
                hasWildBeans = true; // 存在 WildBeans 类型，则为 true
            }
            else
            {
                hasNormal = true; // 存在非 WildBeans 类型，则为 true
            }

            // 同时存在两类植物就无需继续遍历
            if (hasWildBeans && hasNormal)
            {
                break;
            }
        }
    }

    public bool AddPlant(Plant plant)
    {
        // 完全沙化（第4阶段）：只允许种植防风树 DfTree，其余一律拒绝
        if (currentSandStage == SandStage.Stage4 && plant.GetComponent<DfTree>() == null)
        {
            Debug.Log("[Cell] 种植失败：该格已完全沙化，只能种植防风树");
            return false;
        }

        // 种植的是野大豆：已有野大豆 → 拒绝
        if (plant is WildBeans && hasWildBeans)
        {
            Debug.Log("[Cell] 种植失败：已有野大豆，不能重复种野大豆");
            return false;
        }

        // 种植的是普通植物：已有普通植物 → 拒绝
        if (!(plant is WildBeans) && hasNormal)
        {
            Debug.Log("[Cell] 种植失败：已有普通植物，不能重复种普通植物");
            return false;
        }

        // 允许种植，加入列表
        currentPlants.Add(plant);

        // 删除 y 轴偏移逻辑，直接使用格子位置，避免手动微调
        plant.transform.position = transform.position;

        plant.row = this.row;
        plant.col = this.col;
        plant.TransitionToEnable();

        Debug.Log($"[Cell] 种植成功：{plant.GetType().Name}，当前植物数量{currentPlants.Count}个");
        return true;
    }

    public void RemovePlant(Plant plant)
    {
        if (currentPlants.Remove(plant))
        {
            Debug.Log("[Cell] 移除植物成功，剩余植物数量" + currentPlants.Count);
            // 根据 plant 的类型
            if (plant is WildBeans)
            {
                hasWildBeans = false; // 将 hasWildBeans 置为 false
                Debug.Log("[Cell] WildBeans 被移除，hasWildBeans 已置为 false");
            }
            else
            {
                hasNormal = false; // 将 hasNormal 置为 false
                Debug.Log("[Cell] 普通植物被移除，hasNormal 已置为 false");
            }
        }
    }

    // ------------------ 沙化相关：判断是否有防风树 ------------------
    public bool HasDfTree()
    {
        foreach (var plant in currentPlants)
        {
            if (plant != null && plant.GetComponent<DfTree>() != null)
            {
                return true;
            }
        }
        return false;
    }

    // ------------------ 沙化相关：沙化推进逻辑 ------------------
    // 沙化达到 Stage 4 时调用，清除该格的非防风树植物
    public void KillNonDfTreePlants()
    {
        // 倒序遍历，防止边遍历边删除
        for (int i = currentPlants.Count - 1; i >= 0; i--)
        {
            Plant plant = currentPlants[i];
            if (plant == null) continue;

            // 若是防风树，直接跳过
            if (plant.GetComponent<DfTree>() == null)
            {
                Debug.Log($"[Cell] 沙化吞噬：植物 {plant.name} 被沙化掉");

                // 1. 特效（可选）
                // Instantiate(sandBuriedEffect, plant.transform.position, ...);

                // 2. 销毁游戏对象
                Destroy(plant.gameObject);

                // 3. 从列表移除（注意 RemovePlant 可能会修改 list，需小心）
                currentPlants.RemoveAt(i);

                // 4. 更新标志位（hasNormal, hasWildBeans 等）
                // 由 Update() 的统计逻辑接管，下一帧 Update 自动刷新
            }
        }
    }

    // 设置当前格子的沙化阶段
    public void SetSandStage(SandStage stage)
    {
        currentSandStage = stage;
        // 控制范围
        if ((int)currentSandStage > 4) currentSandStage = SandStage.Stage4;
        if ((int)currentSandStage < 0) currentSandStage = SandStage.None;

        UpdateSandVisual();
    }

    // 沙化阶段的显示更新
    void UpdateSandVisual()
    {
        if (sandRenderer == null) return;

        if (currentSandStage == SandStage.None)
        {
            sandRenderer.gameObject.SetActive(false); // 无沙化不显示
            sandRenderer.sprite = null;
        }
        else
        {
            sandRenderer.gameObject.SetActive(true); // 显示沙化
            int index = (int)currentSandStage - 1;
            if (index >= 0 && index < sandSprites.Length)
            {
                sandRenderer.sprite = sandSprites[index];
                Debug.Log("当前沙化阶段：" + currentSandStage);
            }
        }
    }
}
