using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HarvestRainManager : MonoBehaviour
{
    [Header("丰收雨参数")]
    public float triggerInterval = 245f; // 丰收雨间隔：每 4 分 5 秒 (245秒)
    public ParticleSystem rainParticles; // 雨水粒子系统

    [Header("掉卡配置")]
    public GameObject[] harvestCardPrefabs; // 在Inspector拖入：小喷、大喷、冰蘑菇等卡片预制件
    public Transform cardDropTransform;     // 卡片掉落中心点（通常在卡片栏上方或屏幕上方）
    public float dropRangeX = 4f;           // 卡片掉落的X方向随机范围

    private Coroutine healCoroutine;
    private Coroutine dropCardCoroutine;

    void Awake()
    {
        // 确保一开始就停住（粒子平时不播放，由 GameManager 根据 envCount 配置调用 Activate 后才开始循环）
        if (rainParticles != null) rainParticles.Stop();
    }

    /// <summary>
    /// 由 GameManager 在当前关卡 envCount 包含 3（丰收雨）时调用：启动丰收雨循环
    /// </summary>
    public void Activate()
    {
        if (rainParticles != null) rainParticles.Stop();
        StopAllCoroutines(); // 幂等：先停掉可能残留的循环，防止重复启动多个循环协程
        StartCoroutine(RainCycleTimer());
    }

    /// <summary>
    /// 由 GameManager 按当前关卡/波次 envCount 配置调用（与风沙管理器接口一致）。
    /// active = true  → 启用管理器并启动丰收雨循环
    /// active = false → 关闭管理器、停止粒子与所有协程
    /// </summary>
    public void SetEnvironmentState(bool active)
    {
        gameObject.SetActive(active);

        if (active)
        {
            Activate();
        }
        else
        {
            if (rainParticles != null) rainParticles.Stop();
            StopAllCoroutines();
        }
    }

    // 循环协程：每 245 秒触发一次丰收
    private IEnumerator RainCycleTimer()
    {
        while (true)
        {
            // 等待 4 分 5 秒
            yield return new WaitForSeconds(triggerInterval);

            // 触发丰收雨
            StartCoroutine(StartHarvestRain());
        }
    }

    // 丰收雨核心：播放粒子 + 植物回血 + 掉卡
    private IEnumerator StartHarvestRain()
    {
        Debug.Log("[HarvestRain] 丰收雨开始降临！");

        // 1. 下雨持续时长: Duration = 2 * (20 + x)
        Plant[] allPlants = FindObjectsByType<Plant>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int x = allPlants.Length; // 场上植物数量
        float duration = 2f * (20f + x);

        Debug.Log($"[HarvestRain] 场上 {x} 棵植物，持续时长: {duration} 秒");

        // 2. 打开视觉效果
        if (rainParticles != null) rainParticles.Play();

        // 3. 同时启动回血和掉卡协程
        healCoroutine = StartCoroutine(HealPlantsRoutine());
        dropCardCoroutine = StartCoroutine(DropCardRoutine());

        // 4. 等待结束
        yield return new WaitForSeconds(duration);

        // 5. 结束：停止特效和掉落逻辑
        StopRainEvent();
    }

    private void StopRainEvent()
    {
        Debug.Log("[HarvestRain] 丰收雨结束");
        if (rainParticles != null) rainParticles.Stop();

        if (healCoroutine != null) StopCoroutine(healCoroutine);
        if (dropCardCoroutine != null) StopCoroutine(dropCardCoroutine);
    }

    // 协程：每 5 秒全体回血
    private IEnumerator HealPlantsRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);

            // 每次回血前重新获取一份植物列表（因为 5 秒内可能种植或移除，场景会变化）
            Plant[] allPlants = FindObjectsByType<Plant>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (Plant p in allPlants)
            {
                if (p != null && p.plantState == Plant.PlantState.Enable && p.HP > 0)
                {
                    // 恢复上限的 5%
                    int healAmount = Mathf.CeilToInt(p.OriginHP * 0.05f);
                    p.HP += healAmount;

                    // 防止血量超过上限 (需要确认 Plant.cs 是否有 OriginHP / currentMaxHP)
                    // 注意：Plant.cs 的 OriginHP 是公开且可访问的
                    if (p.HP > p.OriginHP)
                    {
                        p.HP = p.OriginHP;
                    }
                }
            }
            Debug.Log("[HarvestRain] 全体植物恢复 5% 血量完成");
        }
    }

    // 协程：每 20 秒掉一张卡片
    private IEnumerator DropCardRoutine()
    {
        if (harvestCardPrefabs == null || harvestCardPrefabs.Length == 0) yield break;

        while (true)
        {
            yield return new WaitForSeconds(20f);

            // 1. 随机选一张
            int randomIndex = Random.Range(0, harvestCardPrefabs.Length);
            GameObject cardGo = Instantiate(harvestCardPrefabs[randomIndex]);

            // 2. 设置初始位置（高空），并给一个目标位置（地面）
            float randomX = Random.Range(-dropRangeX, dropRangeX);
            Vector3 spawnPos = cardDropTransform.position + new Vector3(randomX, 0, 0);

            // 目标位置：向下掉落 2-4 个格子高度
            Vector3 targetPos = spawnPos + new Vector3(0, -Random.Range(3f, 5f), 0);
            targetPos.z = -1f; // 确保在植物前面

            cardGo.transform.position = spawnPos;

            // 3. 设置掉落初始状态
            LootCard lootScript = cardGo.GetComponent<LootCard>();
            if (lootScript != null)
            {
                lootScript.InitDrop(targetPos);
            }
        }
    }
}
