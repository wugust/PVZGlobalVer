using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;
using TMPro;

public class PvZProgressBar : MonoBehaviour
{
    [Header("组件引用")]
    public Image fillImage;
    public Image zombieHead;
    public GameObject[] flags;  // 现在只需2个旗子
    [Tooltip("显示当前关卡名称的文本（FlagMeter 下的 Text (TMP)），留空则自动查找")]
    public TMP_Text levelText;

    [Header("大波回调")]
    public Action<int> OnBigWaveTriggered;  // wave 1 或 2

    private float currentProgress = 0f;
    private bool[] flagTriggered = new bool[2];  // 2个旗子

    private void Start()
    {
        fillImage.fillAmount = 0f;
        zombieHead.enabled = false;
        foreach (var flag in flags) flag.SetActive(false);

        // 未手动拖拽时自动查找进度条下的关卡名称文本
        if (levelText == null) levelText = GetComponentInChildren<TMP_Text>(true);

        // 关卡开始后自动显示当前关卡名称（如"关卡1-9"）
        SetLevelName();
    }

    /// <summary>
    /// 根据 ZombieManager 当前模式/关卡显示关卡名称：
    /// 模式 1 第 9 关 => "关卡1-9"；模式 2 第 1 关 => "关卡2-1"
    /// </summary>
    public void SetLevelName()
    {
        if (levelText == null) return;
        ZombieManager zm = ZombieManager.Instance;
        if (zm == null) return;
        levelText.text = $"关卡{zm.currentModeId}-{zm.currentLevelId}";
    }

    /// <summary>
    /// 设置进度（0~1）。由 UIManager 在僵尸死亡时按参考公式换算后调用，
    /// 旗子/大波回调仍按 0.5 / 1.0 阈值触发（保留现有表现）。
    /// </summary>
    public void SetPercent(float per)
    {
        currentProgress = Mathf.Clamp01(per);
        fillImage.fillAmount = currentProgress;

        zombieHead.enabled = currentProgress > 0f;

        CheckFlags();
    }

    private void CheckFlags()
    {
        float[] thresholds = { 0.5f, 1f };  // 第一大波中点，第二大波终点

        for (int i = 0; i < flags.Length && i < thresholds.Length; i++)
        {
            if (currentProgress >= thresholds[i] && !flagTriggered[i])
            {
                flags[i].SetActive(true);
                flags[i].transform.DOShakePosition(1f, 10f, 10, 90f);

                flagTriggered[i] = true;

                OnBigWaveTriggered?.Invoke(i + 1);
            }
        }
    }
}