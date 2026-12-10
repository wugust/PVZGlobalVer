using UnityEngine;
using UnityEditor;

public class BatchChangeSortingLayer
{
    [MenuItem("Tools/Batch Change Sorting Layer to Game")]  // 在菜单中添加一个工具项
    public static void ChangeSortingLayerToGame()
    {
        // 获取选中的所有 GameObject
        GameObject[] selectedObjects = Selection.gameObjects;

        if (selectedObjects.Length == 0)
        {
            Debug.LogWarning("请先在 Hierarchy 中选中至少一个 GameObject！");
            return;
        }

        int changedCount = 0;

        foreach (GameObject obj in selectedObjects)
        {
            SpriteRenderer renderer = obj.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                // 检查当前是否为 Default 层（可选，用于过滤）
                if (renderer.sortingLayerName == "Default")
                {
                    // 记录原 Order in Layer 值
                    int originalOrder = renderer.sortingOrder;

                    // 修改 Sorting Layer 为 Game，保持 Order 不变
                    renderer.sortingLayerName = "Game";
                    renderer.sortingOrder = originalOrder;

                    changedCount++;
                    Debug.Log($"已修改 {obj.name} 的 Sorting Layer 为 Game，Order 保持为 {originalOrder}");
                }
                else
                {
                    Debug.LogWarning($"{obj.name} 的当前 Sorting Layer 不是 Default，跳过修改。");
                }
            }
            else
            {
                Debug.LogWarning($"{obj.name} 没有 SpriteRenderer 组件，跳过。");
            }
        }

        Debug.Log($"批量修改完成！共修改了 {changedCount} 个对象。");

        // 刷新编辑器视图
        EditorApplication.RepaintHierarchyWindow();
    }
}