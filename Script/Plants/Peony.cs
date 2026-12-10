using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Peony : Plant
{
    [Header("牡丹配置")]
    public GameObject BlastPrefab;       // 落地正常爆炸特效
    public GameObject DieBlastPrefab;    // 死亡/失去Buff时的自爆特效 (请在 Inspector 中拖入)
    public Transform shootPointTransform;
    public PeonyBullet peonyBulletPrefab;
    public bool isShift = false;    
    // 爆炸动画时长，用于协程等待
    public float explosionAnimDuration = 1.0f;

    public override void TransitionToEnable()
    {
        base.TransitionToEnable(); // 强烈建议调用父类的逻辑，保持统一

        // 如果上面调用了 base，这几行其实可以删掉，因为 Plant.cs 里已经写了
        plantState = PlantState.Enable;
        GetComponent<Animator>().enabled = true;
        GetComponent<Collider2D>().enabled = true;

        if (Region != null)
        {
            Region.GetComponent<Collider2D>().enabled = true;
            Region.GetComponent<DetectZombie>().SetRegion();
        }

        // 植物落地启用后，立刻开启“爆炸判定”协程
        StartCoroutine(ExplosionRoutine());
    }

    private IEnumerator ExplosionRoutine()
    {
        // 刚种下时，Animator 默认状态播放爆炸动画
        yield return new WaitForSeconds(explosionAnimDuration);

        // 触发落地的正常爆炸
        Bomb();

        // 爆炸完了，检查是否有丰收 Buff
        if (totalHarvestStacks > 0)
        {
            // 有 Buff：切换为持续作战形态
            Debug.Log("[Peony] 受到丰收祝福，切换为发射形态！");
            if (anim != null)
            {
                anim.SetTrigger("shift");
                isShift = true;
            }
        }
        else
        {
            // 无 Buff：光荣消散（绕过 Die 逻辑，直接清空格子并销毁）
            Debug.Log("[Peony] 爆炸完毕，无祝福，自然消散。");
            SelfRemoveAndDestroy();
        }
    }

    // 手动清理格子并销毁自身的方法
    private void SelfRemoveAndDestroy()
    {
        Cell cell = GetComponentInParent<Cell>();
        if (cell != null)
        {
            cell.RemovePlant(this); // 解除格子占用
        }
        Destroy(gameObject); // 销毁自身
    }

    // 落地正常爆炸
    private void Bomb()
    {
        if (BlastPrefab != null)
        {
            Instantiate(BlastPrefab, transform.position, Quaternion.identity);
        }
    }

    // 重写父类的 Die 方法，用于处理被僵尸咬死或失去 Buff 的自爆
    protected override void Die()
    {
        Debug.Log("[Peony] 触发死亡自爆！");

        // 播放死亡自爆特效
        if (DieBlastPrefab != null)
        {
            Instantiate(DieBlastPrefab, transform.position, Quaternion.identity);
        }

        // 调用父类的 Die，它会处理格子清理和 Destroy 逻辑
        base.Die();
    }

    void Shoot()
    {
        if (peonyBulletPrefab != null && shootPointTransform != null)
        {
            Instantiate(peonyBulletPrefab, shootPointTransform.position, Quaternion.identity);
            AudioManager.Instance.PlayClip(Config.shoot);
        }
    }

    // --- 在 Update 中持续检测 Buff 状态 ---
    // 既然你提到 "wheatBuffStacks 变成 0 会自爆"，我们需要检测它
    protected override void EnableUpdate()
    {
        base.EnableUpdate();

        // 如果牡丹已经切换成了发射形态（代表它之前活下来了），
        // 此时一旦 Buff 归零，立刻触发死亡自爆
        if (plantState == PlantState.Enable && totalHarvestStacks <= 0)
        {
            // 注意：这里需要加个限制，确保不是在落地第一秒（还没判定时）就炸了
            // 可以通过判断是否已经执行过 ExplosionRoutine 来做标记，
            // 但最简单的方式是，只要进入发射状态（假设此时动画不在爆炸），失去 Buff 就死
            if(isShift == true)
            {
                Die();
            }
            
            
        }
    }
}