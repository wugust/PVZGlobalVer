using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System;
using OfficeOpenXml;
using System.IO;
using System.Reflection;

/// <summary>
/// 从 Excel（Assets/Editor/Level1To21Edit.xlsx）的 sheet "zombie" 生成/更新关卡波次数据资产。
/// 约定：第1行为说明，第2行为英文字段名（须与 LevelItem 字段完全一致），数据从第3行开始。
/// 字段说明：id = 关卡类型/模式（1=冒险模式 2=挑战模式），levelId = 关卡名（1=第一关……）。
/// 编辑器加载时自动执行，也可通过菜单 PvZ/从Excel重新生成关卡配置 手动刷新。
/// 只更新 levelDataList（波次数据）；僵尸质量池与类型映射已在 ZombieManager 面板配置，不在此处理。
/// </summary>
[InitializeOnLoad]
public class Startup
{
    static Startup()
    {
        GenerateConfigFromExcel();
    }

    [MenuItem("PvZ/从Excel重新生成关卡配置")]
    public static void GenerateConfigFromExcel()
    {
        string path = Application.dataPath + "/Editor/Level1To21Edit.xlsx";
        FileInfo fileInfo = new FileInfo(path);
        if (!fileInfo.Exists)
        {
            Debug.LogError("[ExcelTrans] Excel 文件不存在：" + path);
            return;
        }

        // 读取已存在的资产（增量更新：保留已有数据），不存在则新建
        LevelData levelData = AssetDatabase.LoadAssetAtPath<LevelData>("Assets/Resources/Level.asset");
        bool isNew = levelData == null;
        if (isNew)
        {
            levelData = (LevelData)ScriptableObject.CreateInstance(typeof(LevelData));
        }

        using (ExcelPackage excelPackage = new ExcelPackage(fileInfo))
        {
            ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets["zombie"];
            if (worksheet == null || worksheet.Dimension == null)
            {
                Debug.LogError("[ExcelTrans] Excel 中没有名为 'zombie' 的 sheet 或 sheet 为空");
                return;
            }

            levelData.levelDataList.Clear();

            Type type = typeof(LevelItem);
            int startRow = worksheet.Dimension.Start.Row;
            int endRow = worksheet.Dimension.End.Row;
            int startCol = worksheet.Dimension.Start.Column;
            int endCol = worksheet.Dimension.End.Column;

            // 数据从第1行(说明) + 第2行(表头) 之后开始
            for (int i = startRow + 2; i <= endRow; i++)
            {
                LevelItem item = new LevelItem();
                for (int j = startCol; j <= endCol; j++)
                {
                    object headerObj = worksheet.GetValue(2, j);
                    if (headerObj == null) continue;             // 空表头跳过

                    string header = headerObj.ToString();
                    FieldInfo field = type.GetField(header);
                    if (field == null) continue;                 // 未知字段跳过

                    object cellValue = worksheet.GetValue(i, j);
                    if (cellValue == null) continue;             // 空单元格跳过（保留默认值）

                    try
                    {
                        // 字符串字段（如 zombieType "0,1"、envCount "1,2"）用 .Text 原样读入，
                        // 避免 Convert.ChangeType 丢失逗号/转换失败；其他字段按类型转换
                        if (field.FieldType == typeof(string))
                        {
                            string raw = worksheet.Cells[i, j].Text;
                            field.SetValue(item, string.IsNullOrWhiteSpace(raw) ? "" : raw.Trim());
                        }
                        else
                        {
                            field.SetValue(item, Convert.ChangeType(cellValue, field.FieldType));
                        }
                    }
                    catch (Exception e)
                    {
                        Debug.LogWarning($"[ExcelTrans] 第{i}行第{j}列({header})转换失败：{e.Message}");
                    }
                }
                levelData.levelDataList.Add(item);
            }
        }

        // 注意：僵尸质量池与类型映射已移至 ZombieManager 面板配置，这里只负责波次数据

        if (isNew)
        {
            AssetDatabase.CreateAsset(levelData, "Assets/Resources/Level.asset");
        }
        else
        {
            EditorUtility.SetDirty(levelData);
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[ExcelTrans] 已读取 {levelData.levelDataList.Count} 行波次数据 -> Assets/Resources/Level.asset");
    }
}
