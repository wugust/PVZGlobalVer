using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Clematis : Plant
{
    // Start is called before the first frame update
    // 注意：不再声明 private new Animator anim（那会隐藏基类 Plant.anim 且从未赋值导致空引用），
    // 直接用基类在 Awake 中自动获取的 anim。
    public float healTimer = 7;
    public float healTime = 8;
    public GameObject sunPrefab;
    public float produceDuration = 30;
    public float produceTimer = 0;
    public GameObject HealPrefab;

    public int healHP = 100;
    public float jumpMinDistance = 0.3f;
    public float jumpMaxDistance = 1;
    public Transform healSpawnPoint;
    


    float HPPercent;
    

    // Update is called once per frame

    private void Update()
    {
        HandleSelfHeal();
        // 模拟基类 Plant.Update 的状态机：Disable（预览/未种植）时不执行 EnableUpdate 计时
        switch (plantState)
        {
            case PlantState.Disable:
                DisableUpdate();
                break;
            case PlantState.Enable:
                EnableUpdate();
                break;
        }
    }

    private void HandleSelfHeal()
    {
        // Only heal while HP is below the threshold (i.e., being bitten)
        if (HP < OriginHP && HP > 0)
        {
            healTimer += Time.deltaTime;

            if (healTimer >= healTime)
            {
                var before = HP;
                HP += healHP;

                anim.SetTrigger("Healing"); // 可在 Animator 里加一个“Heal”触发器

                // 如果你的 Plant 基类里有 MaxHP，上限保护可启用以下一行（按你的字段名修改）
                HP = Mathf.Min(HP, OriginHP);

                healTimer = 0;

                Debug.Log($"Clematis 自愈 +{healHP}，{before} -> {HP}");
                
            }
        }
        else
        {
            // 不处于“被啃咬”状态时，重置计时器
            healTimer = 0;
        }
    }
    protected override void EnableUpdate()
    {
        produceTimer += Time.deltaTime;

        if (produceTimer > produceDuration)
        {
            produceTimer = 0;
            anim.SetTrigger("Shine");
        }
    }
    public void ProduceSun()
    {
        GameObject go = GameObject.Instantiate(sunPrefab, transform.position,Quaternion.identity);

        float distance = Random.Range(jumpMinDistance, jumpMaxDistance);
        distance = Random.Range(0, 2) < 1 ? -distance : distance;
        Vector3 position = transform.position;
        position.x += distance;
        Debug.Log($"生产阳光25");

        go.GetComponent<SunAnim>().JumpTo(position);
    }
    public void healing()
    {
        if (HealPrefab == null || healSpawnPoint == null) return;

        // 在生产点的位置生成
        Instantiate(HealPrefab, healSpawnPoint.position, healSpawnPoint.rotation);
    

    }




}
