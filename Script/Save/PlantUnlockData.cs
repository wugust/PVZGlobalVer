using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 植物解锁表（每关指定奖励一个植物）。
/// 初始可用植物 + 冒险模式逐关奖励 + 挑战模式逐关奖励。
///
/// 运行时由 SaveManager 加载 Resources/AdventureUnlocks.asset；
/// 若资源不存在则回退到内置默认映射（与 1-x/2-x 关卡配置一致）。
/// 可在 Inspector 用 "PvZ/生成默认植物解锁表" 菜单生成 asset 后再自行修改。
/// </summary>
[CreateAssetMenu(menuName = "PvZ/植物解锁表", fileName = "AdventureUnlocks", order = 0)]
public class PlantUnlockData : ScriptableObject
{
    [Header("初始可用植物（无需通关任何关卡）")]
    public List<int> basePlantIds = new List<int>();

    [Header("冒险模式：通关 levelId 后解锁 plantId")]
    public List<LevelUnlockItem> adventureRewards = new List<LevelUnlockItem>();

    [Header("挑战模式：通关 levelId 后解锁 plantId")]
    public List<LevelUnlockItem> challengeRewards = new List<LevelUnlockItem>();

    /// <summary>内置默认映射（用户提供）</summary>
    public static PlantUnlockData CreateDefault()
    {
        PlantUnlockData data = CreateInstance<PlantUnlockData>();

        data.basePlantIds = new List<int> { 0, 1, 2, 3 };

        // 冒险模式：1-1~1-8 → plantId 4~11；1-9 无奖励；1-10~1-19 → plantId 12~21
        data.adventureRewards = new List<LevelUnlockItem>
        {
            new LevelUnlockItem { levelId = 1, plantId = 4 },
            new LevelUnlockItem { levelId = 2, plantId = 5 },
            new LevelUnlockItem { levelId = 3, plantId = 6 },
            new LevelUnlockItem { levelId = 4, plantId = 7 },
            new LevelUnlockItem { levelId = 5, plantId = 8 },
            new LevelUnlockItem { levelId = 6, plantId = 9 },
            new LevelUnlockItem { levelId = 7, plantId = 10 },
            new LevelUnlockItem { levelId = 8, plantId = 11 },
            // levelId 9：本关不奖励新植物
            new LevelUnlockItem { levelId = 10, plantId = 12 },
            new LevelUnlockItem { levelId = 11, plantId = 13 },
            new LevelUnlockItem { levelId = 12, plantId = 14 },
            new LevelUnlockItem { levelId = 13, plantId = 15 },
            new LevelUnlockItem { levelId = 14, plantId = 16 },
            new LevelUnlockItem { levelId = 15, plantId = 17 },
            new LevelUnlockItem { levelId = 16, plantId = 18 },
            new LevelUnlockItem { levelId = 17, plantId = 19 },
            new LevelUnlockItem { levelId = 18, plantId = 20 },
            new LevelUnlockItem { levelId = 19, plantId = 21 },
        };

        // 挑战模式：2-1 → plantId 22；2-2 → plantId 23
        data.challengeRewards = new List<LevelUnlockItem>
        {
            new LevelUnlockItem { levelId = 1, plantId = 22 },
            new LevelUnlockItem { levelId = 2, plantId = 23 },
        };

        return data;
    }
}

/// <summary>一条"通关某关 → 解锁某植物"的记录</summary>
[Serializable]
public class LevelUnlockItem
{
    public int levelId;   // 通关的关卡号
    public int plantId;   // 解锁的植物 id
}
