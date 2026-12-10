using UnityEngine;
using System.Collections;

public class UIShake : MonoBehaviour
{
    [Header("抖动设置")]
    public float shakeAmount = 0.1f;  // 抖动幅度（推荐 0.05~0.15，太大丑陋）

    private Vector3 originalPos;
    private bool isShaking = false;

    private void Awake()
    {
        originalPos = transform.localPosition;
    }

    // 外部调用：开始无限抖动（Animator Event 调用）
    public void StartShake()
    {
        if (!isShaking)
        {
            StartCoroutine(ShakeCoroutine());
        }
    }

    // 外部调用：停止抖动并恢复原位（Animator Event 调用）
    public void StopShake()
    {
        if (isShaking)
        {
            StopAllCoroutines();
            transform.localPosition = originalPos;
            isShaking = false;
        }
    }

    IEnumerator ShakeCoroutine()
    {
        isShaking = true;

        while (isShaking)
        {
            // 随机小偏移（平面抖动，可改成 Vector3 如果想 Z 轴也动）
            Vector3 randomOffset = originalPos + Random.insideUnitSphere * shakeAmount;
            randomOffset.z = originalPos.z;  // 保持 Z 不变（UI 通常 2D）

            transform.localPosition = randomOffset;

            yield return null;  // 每帧抖动一次，频率高
        }

        // 退出循环后恢复原位（安全起见）
        transform.localPosition = originalPos;
    }
}