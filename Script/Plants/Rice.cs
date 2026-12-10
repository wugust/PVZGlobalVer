using System.Collections.Generic;
using UnityEngine;

public class Rice : Plant
{
    // 种植/移除事件：SunRiseUI 订阅后自行维护"场上水稻数量"
    public static event System.Action OnRicePlanted;
    public static event System.Action OnRiceRemoved;

    public static int GlobalRiceStacks { get; private set; } = 0;
    public const int MaxGlobalStacks = 10;

    // 场上实际存在的水稻数量（供 SunRiseUI 初始化计数用）
    public static int ActiveRiceCount => activeRicePlants.Count;

    private static HashSet<Rice> activeRicePlants = new HashSet<Rice>();
    private bool amIActive = false;
    public GameObject bigSunPrefab;
    [Header("由我在 Inspector 拖入的阳光图标物体（种植后直接显示）")]
    public GameObject SunSprite;
    public float produceDuration = 20f;
    public float jumpMinDistance = 0.3f;
    public float jumpMaxDistance = 1f;

    private float produceTimer = 25f;

    public override void TransitionToEnable()
    {
        base.TransitionToEnable();

        if (!amIActive)
        {
            amIActive = true;
            activeRicePlants.Add(this);
            SyncGlobalBuff();
            // 通知 SunRiseUI：场上新增一株水稻
            OnRicePlanted?.Invoke();
        }

        if (SunSprite != null)
        {
            SunSprite.SetActive(true);
        }
        else
        {
            Debug.LogWarning("[Rice] SunSprite 未拖入，无法显示阳光图标物体");
        }

        Debug.Log($"[Rice] 种植水稻成功，当前全球水稻叠加数: {GlobalRiceStacks}");
    }

    public override void RefreshBuffEffects()
    {
        base.RefreshBuffEffects();
    }

    private void SyncGlobalBuff()
    {
        GlobalRiceStacks = Mathf.Min(activeRicePlants.Count, MaxGlobalStacks);

        Plant[] allPlants = FindObjectsOfType<Plant>();
        foreach (var p in allPlants)
        {
            if (p == null) continue;
            p.riceBuffStacks = GlobalRiceStacks;
            p.RefreshBuffEffects();
        }
    }

    protected override void Die()
    {
        if (amIActive)
        {
            amIActive = false;
            activeRicePlants.Remove(this);
            SyncGlobalBuff();
            // 通知 SunRiseUI：水稻死亡，场上减一
            OnRiceRemoved?.Invoke();
        }
        base.Die();
    }

    private void OnDestroy()
    {
        if (amIActive)
        {
            amIActive = false;
            activeRicePlants.Remove(this);
            SyncGlobalBuff();
            // 通知 SunRiseUI：水稻被铲除/销毁，场上减一
            OnRiceRemoved?.Invoke();
        }
    }

    protected override void EnableUpdate()
    {
        produceTimer += Time.deltaTime;

        // 生产计时：用动态时长（受水稻叠加 buff 影响）
        float currentDuration = GetProduceDuration(produceDuration);

        if (produceTimer > currentDuration)
        {
            produceTimer = 0;
            anim.SetTrigger("IsGlowing");
        }
    }

    public void ProduceSun()
    {
        GameObject go = GameObject.Instantiate(bigSunPrefab, transform.position,Quaternion.identity);

        float distance = Random.Range(jumpMinDistance, jumpMaxDistance);
        distance = Random.Range(0, 2) < 1 ? -distance : distance;
        Vector3 position = transform.position;
        position.x += distance;

        go.GetComponent<SunAnim>().JumpTo(position);
    }
    
}
