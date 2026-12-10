using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Locust : MonoBehaviour
{
    public float moveSpeed = 5f; // 蝗虫飞行的速度

    private Plant targetPlant;
    private NewZombie ownerZombie;

    // 供僵尸调用，初始化蝗虫的目标和主人
    public void Init(Plant target, NewZombie owner)
    {
        targetPlant = target;
        ownerZombie = owner;

        // 开始完整的行为流程
        StartCoroutine(SwarmBehavior());
    }

    private IEnumerator SwarmBehavior()
    {
        // ================= 阶段 1：飞向植物 =================
        while (targetPlant != null && Vector2.Distance(transform.position, targetPlant.transform.position) > 0.1f)
        {
            // 朝着植物匀速移动
            transform.position = Vector3.MoveTowards(transform.position, targetPlant.transform.position, moveSpeed * Time.deltaTime);
            yield return null; // 等待下一帧
        }

        // ================= 阶段 2：啃食植物 =================
        // 有可能在飞行途中，植物已经被其他僵尸吃掉了，所以要判空
        if (targetPlant != null)
        {
            // TODO: 你可以在这里播放蝗虫群啃食的动画 (anim.SetTrigger("Eat")等)
            Debug.Log("[Locust] 抵达目标，开始啃食3秒...");

            // 等待3秒
            yield return new WaitForSeconds(3f);

            // 3秒后，如果植物还活着，直接秒杀它
            if (targetPlant != null)
            {
                // 借用 Plant.cs 自带的 TakeDamage 逻辑，输入极大的伤害确保致死
                targetPlant.TakeDamage(99999);
                Debug.Log("[Locust] 啃食完毕，植物死亡！");
            }
        }

        // ================= 阶段 3：飞回僵尸 =================
        // 如果主人还活着，就飞回去
        if (ownerZombie != null && ownerZombie.currentHP > 0)
        {
            while (ownerZombie != null && ownerZombie.currentHP > 0 && Vector2.Distance(transform.position, ownerZombie.transform.position) > 0.1f)
            {
                transform.position = Vector3.MoveTowards(transform.position, ownerZombie.transform.position, moveSpeed * Time.deltaTime);
                yield return null;
            }
        }

        // ================= 阶段 4：销毁自身 =================
        // 不论是飞回了僵尸身上，还是僵尸已经死了，最后蝗虫群都会消散
        Destroy(gameObject);
    }

    public void StopEatingAndReturn()
    {
        // 1. 强制停止当前的 SwarmBehavior 协程
        StopAllCoroutines();

        // 2. 检查主人是否还在
        if (ownerZombie != null && ownerZombie.currentHP > 0)
        {
            Debug.Log("[Locust] 被击退！中断啃食，飞回主人身边。");
            // 3. 开启回程协程 (可以直接调用你之前写的逻辑或新开一个)
            StartCoroutine(ReturnRoutine());
        }
        else
        {
            // 如果主人没了，蝗虫直接消失或触发其他逻辑
            Destroy(gameObject);
        }
    }

    private IEnumerator ReturnRoutine()
    {
        // 飞回逻辑：这里复用你之前的 MoveTowards 代码
        while (ownerZombie != null && Vector2.Distance(transform.position, ownerZombie.transform.position) > 0.1f)
        {
            transform.position = Vector2.MoveTowards(transform.position, ownerZombie.transform.position, moveSpeed * Time.deltaTime);
            yield return null;
        }
        // 回到主人处后销毁或隐藏
        Destroy(gameObject);
    }

}