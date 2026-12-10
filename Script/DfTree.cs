using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class DfTree : Plant
{
    [Header("塞罕坝特有属性")]
    public int damageState1 = 4000;
    public int damageState2 = 2000;
    private bool isHealing = false;
    PlantState plantState = PlantState.Disable;

    private void Start()
    {
        TransitionToDisable();
        OriginHP = HP;
    }


    private void Update()
    {
        switch (plantState)
        {
            case PlantState.Disable:
                DisableUpdate();
                break;
            case PlantState.Enable:
                EnableUpdate();
                break;
            default:
                break;
        }


        if (HP <= 4000)
        {
            // 切换破损状态2图片/动画
            anim.SetTrigger("Break");
        }
        else if (HP <= 2000)
        {
            // 切换破损状态1图片/动画
            anim.SetTrigger("bigBreak");
        }
    }

    protected override void EnableUpdate()
    {
        base.EnableUpdate();

        // 监听沙尘暴状态改变动画
        if (SandStormManager.Instance != null)
        {
            bool isStorming = SandStormManager.Instance.IsStormActive;
            if (isStorming)
            {
                anim.SetBool("storm", isStorming);
                Debug.Log("SandStorming");
            }
            else
            {
                anim.SetBool("storm", isStorming);
            }
        }
    }

    // 当植物种下并启用后
    public void StartHealing()
    {
        if (!isHealing)
        {
            isHealing = true;
            StartCoroutine(HealSandRoutine());
        }
    }

    // 覆写父类的TransitionToEnable以启动治沙
    public new void TransitionToEnable() // 注意：如果父类是virtual用override，否则用new
    {
        base.TransitionToEnable();
        StartHealing();
    }

    IEnumerator HealSandRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(10f); // 每10秒治沙一次

            // 获取所在格子的脚本
            // 假设通过射线检测或者位置查找找到自己所在的Cell
            // 这里简化为查找全局管理器中的Cell引用
            if (SandStormManager.Instance != null)
            {
                // 假设你知道自己的 row 和 col (可以通过 transform.position 计算，或者种植时赋值)
                // 这里假设种植时 Cell 会把 col 也赋值给 Plant (需要在 Cell.AddPlant 中补充)
                // 暂时用一种查找方式：
                SandStormManager.Instance.HealRow( this.row, this.col);
            }
        }
    }

    
}
