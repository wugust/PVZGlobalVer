using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// 总关卡波次配置（Assets/Resources/Level.asset）。
/// 波次数据由 Editor/ExcelTrans.cs 从 Excel（Level1To21Edit.xlsx）自动生成。
/// 僵尸质量池（level1~5Zombies）与类型映射（typePrefabs）已移至 ZombieManager 面板拖拽配置。
/// </summary>
public class LevelData : ScriptableObject
{
    [Header("Excel 生成的波次数据（勿手改，由工具刷新）")]
    public List<LevelItem> levelDataList = new List<LevelItem>();
}

/// <summary>
/// Excel 一行波次数据（字段名须与 Excel 第2行表头完全一致）
/// </summary>
[System.Serializable]
public class LevelItem
{
    public int id;           // 关卡类型/模式（Excel 表头 id：1=冒险模式 2=挑战模式）
    public int levelId;      // 关卡id（1=第一关，2=第二关……）
    public int progressId;   // 所属进度（波次）
    public int waveTime;     // 波次间隔：本波结束后到下一波开始的间隔时间
    public int createTime;   // 生成间隔时间
    public string zombieType; // 允许的僵尸类型，半角逗号分隔，如 "0,1"（空=不限制）
    public int bornPos;      // 生成位置（0=随机，>0=指定生成点索引）
    public int bornQuality;  // 生成质量数（总质量）
    public int maxLevel;     // 生成最高等级（1~5）
    public string envCount;  // 环境：逗号分隔数字，0无 1风沙 2高炉 3丰收雨，可叠加如 "1,2"

    /// <summary>当前行环境是否包含指定数字（如 HasEnv(2) 判断是否高炉环境）</summary>
    public bool HasEnv(int env)
    {
        if (string.IsNullOrEmpty(envCount)) return false;
        // 兼容全角逗号 "1，2" 与半角逗号 "1,2"
        string[] parts = envCount.Replace('，', ',').Split(',');
        foreach (string part in parts)
        {
            int v;
            if (int.TryParse(part.Trim(), out v) && v == env) return true;
        }
        return false;
    }
}
