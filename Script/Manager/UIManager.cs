using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UI 管理器：订阅 ZombieManager.OnWaveZombieDied（僵尸死亡事件）驱动关卡进度条。
/// 进度区间：按当前关卡各波次 bornQuality 占总质量的比例加权分配（替代参考实现的 progressPercent 表）。
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Header("进度条")]
    public PvZProgressBar progressBar;

    // 每波（按 progressId 升序）结束位置：累计质量占比，长度 = 波次数
    private List<int> waveProgressIds = new List<int>();
    private List<float> waveEndPercents = new List<float>();

    private void Awake()
    {
        instance = this;
        if (progressBar == null) progressBar = FindObjectOfType<PvZProgressBar>();
    }

    private void OnEnable()
    {
        if (ZombieManager.Instance != null)
        {
            ZombieManager.Instance.OnWaveZombieDied += UpdateProgressPanel;
        }
    }

    private void OnDisable()
    {
        if (ZombieManager.Instance != null)
        {
            ZombieManager.Instance.OnWaveZombieDied -= UpdateProgressPanel;
        }
    }

    /// <summary>
    /// 关卡开始（生成第一波前）由 GameManager 调用：
    /// 计算本关各波结束区间、进度归零。
    /// </summary>
    public void InitProgressPanel()
    {
        ComputeWaveEndPercents();
        if (progressBar != null) progressBar.SetPercent(0);
    }

    // 按 bornQuality 加权计算每波结束位置（参考实现的 progressPercent 表由本方法自动推导）
    private void ComputeWaveEndPercents()
    {
        waveProgressIds.Clear();
        waveEndPercents.Clear();

        ZombieManager zm = ZombieManager.Instance;
        if (zm == null || zm.levelData == null) return;

        List<LevelItem> waves = zm.levelData.levelDataList.FindAll(r => r.id == zm.currentModeId && r.levelId == zm.currentLevelId);
        if (waves.Count == 0) return;

        // 同一 progressId 的多行合并为一个波，质量相加
        Dictionary<int, int> qualityByWave = new Dictionary<int, int>();
        foreach (LevelItem w in waves)
        {
            if (!qualityByWave.ContainsKey(w.progressId)) qualityByWave[w.progressId] = 0;
            qualityByWave[w.progressId] += w.bornQuality;
        }

        List<int> ids = new List<int>(qualityByWave.Keys);
        ids.Sort();

        float total = 0f;
        foreach (int id in ids) total += qualityByWave[id];
        if (total <= 0f) return;

        float acc = 0f;
        foreach (int id in ids)
        {
            acc += qualityByWave[id];
            waveProgressIds.Add(id);
            waveEndPercents.Add(acc / total);
        }
    }

    // 僵尸死亡回调（订阅 ZombieManager.OnWaveZombieDied）：按参考实现 UpdateProgressPanel 公式刷新进度
    private void UpdateProgressPanel(LevelItem row, int remainCount)
    {
        ZombieManager zm = ZombieManager.Instance;
        if (zm == null || progressBar == null) return;

        // 当前波僵尸总数（本波已生成数）
        int progressNum = zm.CurrentWaveTotalCount;
        if (progressNum <= 0) return;

        // 当前波内进度 = 已死亡数 / 本波总数
        float percent = (float)(progressNum - remainCount) / progressNum;

        // 换算到总进度：当前波区间 [lastEnd, curEnd] 内线性插值
        int idx = waveProgressIds.IndexOf(row.progressId);
        if (idx < 0) return;

        float curEnd = waveEndPercents[idx];
        float lastEnd = idx > 0 ? waveEndPercents[idx - 1] : 0f;

        float finalPercent = percent * (curEnd - lastEnd) + lastEnd;
        progressBar.SetPercent(finalPercent);
    }
}
