using UnityEngine;
// 移除 using System.Diagnostics;

public class Tracker : MonoBehaviour
{
    private void Awake()
    {
        Debug.Log($"[Tracker] Cell {name} 初始状态: Active = {gameObject.activeSelf}");
    }

    private void OnDisable()
    {
        Debug.LogError($"[Tracker] Cell 被禁用: {name} 在帧 {Time.frameCount}");

        // 全限定名，避免冲突
        System.Diagnostics.StackTrace stackTrace = new System.Diagnostics.StackTrace(true);
        Debug.LogError(stackTrace.ToString());
    }

    private void OnEnable()
    {
        Debug.Log($"[Tracker] Cell 被启用: {name}");
    }
}