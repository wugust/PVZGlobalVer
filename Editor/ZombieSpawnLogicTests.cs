using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 验证 ZombieManager 的波次生成降级逻辑：
/// 模拟"第 2 波只配置 zombieType=0,1 且等级 3/4 池中没有 type0/type1 僵尸"的场景，
/// 抽到等级 3/4 时应自动降级到 1/2，而不是 break 导致整波 0 只僵尸。
/// 菜单：Tools -> Zombie -> 降级逻辑测试
/// </summary>
public static class ZombieSpawnLogicTests
{
    private static int failCount;

    [MenuItem("Tools/Zombie/降级逻辑测试")]
    public static void RunTests()
    {
        failCount = 0;
        Debug.Log("=== 开始测试：第 2 波 zombieType=0,1 / maxLevel=4 / 等级3,4无候选 ===");

        TestPickSpawnLevelAlwaysFallback();
        TestPickSpawnLevelNeverZero();
        TestPickSpawnLevelAllEmpty();
        TestFullWaveLoopNoEarlyBreak();
        TestParseTypes();

        Debug.Log(failCount == 0
            ? "=== 全部测试通过 ==="
            : $"=== 测试结束：{failCount} 项失败 ===");
    }

    // 场景：只有等级1有候选 -> 无论抽到几级都应降级到 1
    private static void TestPickSpawnLevelAlwaysFallback()
    {
        Func<int, bool> hasCandidates = l => l == 1;
        MethodInfo method = typeof(ZombieManager).GetMethod("PickSpawnLevel",
            BindingFlags.Static | BindingFlags.NonPublic);

        bool ok = true;
        for (int seed = 0; seed < 200; seed++)
        {
            UnityEngine.Random.InitState(seed);
            int level = (int)method.Invoke(null, new object[] { 4, 4, hasCandidates });
            if (level != 1) { ok = false; break; }
        }
        Assert(ok, "抽到任何等级都应降级到唯一有候选的等级 1");
    }

    // 场景：等级1/2有候选，等级3/4无候选（第2波真实情况）-> 返回值恒为 1 或 2，永不为 0
    private static void TestPickSpawnLevelNeverZero()
    {
        Func<int, bool> hasCandidates = l => l == 1 || l == 2;
        MethodInfo method = typeof(ZombieManager).GetMethod("PickSpawnLevel",
            BindingFlags.Static | BindingFlags.NonPublic);

        bool ok = true;
        for (int seed = 0; seed < 200; seed++)
        {
            UnityEngine.Random.InitState(seed);
            int level = (int)method.Invoke(null, new object[] { 4, 4, hasCandidates });
            if (level != 1 && level != 2) { ok = false; break; }
        }
        Assert(ok, "等级3/4无候选时，结果应恒为 1 或 2（降级生效），不会返回 0");
    }

    // 场景：所有等级都无候选 -> 应返回 0（终止本波）
    private static void TestPickSpawnLevelAllEmpty()
    {
        MethodInfo method = typeof(ZombieManager).GetMethod("PickSpawnLevel",
            BindingFlags.Static | BindingFlags.NonPublic);

        int level = (int)method.Invoke(null, new object[] { 4, 4, new Func<int, bool>(l => false) });
        Assert(level == 0, "所有等级均无候选时应返回 0");
    }

    // 完整波次循环（模拟 SpawnWave 的 while 循环）：
    // remaining=4，等级1/2可用 -> 循环必须耗尽剩余质量，不能因返回 0 提前终止
    private static void TestFullWaveLoopNoEarlyBreak()
    {
        Func<int, bool> hasCandidates = l => l == 1 || l == 2;
        MethodInfo method = typeof(ZombieManager).GetMethod("PickSpawnLevel",
            BindingFlags.Static | BindingFlags.NonPublic);

        bool anyEarlyBreak = false;
        int totalSpawned = 0;
        for (int seed = 0; seed < 200; seed++)
        {
            UnityEngine.Random.InitState(seed);
            int remaining = 4;
            int spawned = 0;
            while (remaining > 0)
            {
                int level = (int)method.Invoke(null, new object[] { 4, remaining, hasCandidates });
                if (level <= 0) { anyEarlyBreak = true; break; }
                remaining -= level;
                spawned++;
            }
            totalSpawned += spawned;
        }
        Assert(!anyEarlyBreak, "完整波次循环中不应提前终止（返回 0）");
        Assert(totalSpawned > 0, "200 轮完整波次循环累计生成僵尸数应 > 0");
    }

    // 验证 zombieType 读取：逗号分割解析 + 全类型列表视为不限制(null)
    private static void TestParseTypes()
    {
        MethodInfo method = typeof(ZombieManager).GetMethod("ParseTypes",
            BindingFlags.Instance | BindingFlags.NonPublic);

        GameObject go = new GameObject("__zombie_test_holder__");
        ZombieManager cachedInstance = ZombieManager.Instance;
        ZombieManager manager = go.AddComponent<ZombieManager>();
        try
        {
            // "0,1" -> [0,1]，共 2 个类型
            var r1 = (List<int>)method.Invoke(manager, new object[] { "0,1" });
            Assert(r1 != null && r1.Count == 2 && r1.Contains(0) && r1.Contains(1),
                "zombieType='0,1' 应解析为 [0,1] 两个类型");

            // 全角逗号
            var r2 = (List<int>)method.Invoke(manager, new object[] { "0，1" });
            Assert(r2 != null && r2.Count == 2 && r2.Contains(0) && r2.Contains(1),
                "zombieType='0，1'(全角逗号) 应解析为 [0,1]");

            // 空字符串 -> null（不限制）
            var r3 = method.Invoke(manager, new object[] { "" });
            Assert(r3 == null, "zombieType 为空应返回 null（不限制）");

            // 0~11 全部列出 -> null（不限制）
            var r4 = method.Invoke(manager, new object[] { "0,1,2,3,4,5,6,7,8,9,10,11" });
            Assert(r4 == null, "zombieType 列出全部 12 种类型应返回 null（不限制）");

            // 部分类型（如只允许 type0）-> 只含 0
            var r5 = (List<int>)method.Invoke(manager, new object[] { "0" });
            Assert(r5 != null && r5.Count == 1 && r5[0] == 0, "zombieType='0' 应解析为 [0]");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(go);
            // Instance 的 setter 是 private，通过反射恢复被 AddComponent Awake 覆盖的单例
            typeof(ZombieManager).GetProperty("Instance", BindingFlags.Static | BindingFlags.Public)
                .SetValue(null, cachedInstance);
        }
    }

    private static void Assert(bool condition, string message)
    {
        if (condition)
        {
            Debug.Log($"[通过] {message}");
        }
        else
        {
            failCount++;
            Debug.LogError($"[失败] {message}");
        }
    }
}
