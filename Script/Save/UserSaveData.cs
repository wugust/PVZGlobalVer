using System;
using UnityEngine;

/// <summary>
/// 单个用户存档数据（= SaveData 目录下的一个 json 文件）。
/// 只记录两种模式的最高通关关卡，用于：
///   1. 决定进入某关前能选择哪些植物种子包；
///   2. 判断关卡是否解锁（线性推进）。
/// </summary>
[Serializable]
public class UserSaveData
{
    public string userName;              // 用户名（= 文件名）
    public int adventureMaxLevel = 0;    // 冒险模式(1-x)已通关最高关卡号，0=一关未通
    public int challengeMaxLevel = 0;    // 挑战模式(2-x)已通关最高关卡号，0=一关未通

    /// <summary>新用户默认数据</summary>
    public static UserSaveData CreateNew(string name)
    {
        return new UserSaveData { userName = name };
    }
}
