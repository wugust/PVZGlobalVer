using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 挂在 Canvas 子物体 SunSprites 上。
/// 其下两个子物体各挂一个 Image：场上存在水稻（Rice）数量 >= 1 时显示它们。
/// 计数来源：订阅 Rice.OnRicePlanted / OnRiceRemoved 事件，自己维护场上水稻数量。
/// </summary>
public class SunRiseUI : MonoBehaviour
{
    private int riceCount = 0;
    private Image[] sunImages;

    private void Awake()
    {
        // 收集 SunSprites 下的 Image（含 inactive 的），排除挂在自身上的
        List<Image> images = new List<Image>();
        foreach (Image img in GetComponentsInChildren<Image>(true))
        {
            if (img.transform != transform) images.Add(img);
        }
        sunImages = images.ToArray();

        // 初始计数：场景预置 / 订阅前已种植的水稻
        riceCount = Rice.ActiveRiceCount;

        // 订阅水稻种植/移除事件
        Rice.OnRicePlanted += HandleRicePlanted;
        Rice.OnRiceRemoved += HandleRiceRemoved;

        RefreshVisibility();
    }

    private void OnDestroy()
    {
        Rice.OnRicePlanted -= HandleRicePlanted;
        Rice.OnRiceRemoved -= HandleRiceRemoved;
    }

    private void HandleRicePlanted()
    {
        riceCount++;
        RefreshVisibility();
    }

    private void HandleRiceRemoved()
    {
        riceCount = Mathf.Max(0, riceCount - 1);
        RefreshVisibility();
    }

    // 场上水稻 >= 1 时显示两个 Image 子物体，否则隐藏
    private void RefreshVisibility()
    {
        bool visible = riceCount >= 1;
        if (sunImages == null) return;
        foreach (var img in sunImages)
        {
            if (img != null) img.gameObject.SetActive(visible);
        }
    }
}
