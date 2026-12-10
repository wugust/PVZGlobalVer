using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 编辑器工具：一键生成 Resources/AdventureUnlocks.asset（植物解锁表）。
/// 菜单：PvZ/生成默认植物解锁表
/// 生成后可选中该 asset，在 Inspector 里自由调整每关奖励的植物。
/// </summary>
public static class PlantUnlockDataGenerator
{
    private const string AssetPath = "Assets/Resources/AdventureUnlocks.asset";

    [MenuItem("PvZ/生成默认植物解锁表")]
    public static void CreateDefault()
    {
        if (!Directory.Exists("Assets/Resources"))
        {
            Directory.CreateDirectory("Assets/Resources");
            AssetDatabase.Refresh();
        }

        if (File.Exists(AssetPath))
        {
            Debug.Log("[PlantUnlockDataGenerator] 已存在 AdventureUnlocks.asset，未覆盖（如需重建请先删除该文件）");
            return;
        }

        PlantUnlockData data = PlantUnlockData.CreateDefault();
        AssetDatabase.CreateAsset(data, AssetPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[PlantUnlockDataGenerator] 已生成默认植物解锁表：" + AssetPath);
    }
}
