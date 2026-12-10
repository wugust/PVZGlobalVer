using UnityEngine;
using DG.Tweening;

public class LootCard : MonoBehaviour
{
    public GameObject plantPrefab; // 在预制体里设置掉落的植物预制体

    [Header("掉落设置")]
    public float jumpPower = 2f;    // 跳跃高度
    public float duration = 1.2f;   // 掉落持续时间

    [Header("自动消失")]
    public float autoDestroyTime = 10f; // 如果不捡，多少秒后消失

    private bool isPickedUp = false;

    // 由 HarvestRainManager 调用，或者在 Start 里执行
    public void InitDrop(Vector3 targetPos)
    {
        // 1. 使用 DOTween 制作跳跃落地效果
        // 从当前位置（空中）跳到目标位置（草地某个点）
        transform.DOJump(targetPos, jumpPower, 1, duration)
            .SetEase(Ease.OutBounce) // 落地带点弹跳感
            .OnComplete(() => {
                // 落地后可以加一个晃动动画提醒玩家拾取
                transform.DOKill();
                transform.DOScale(1.1f, 0.5f).SetLoops(-1, LoopType.Yoyo);
            });

        // 2. 开启自动消失倒计时
        Destroy(gameObject, autoDestroyTime);
    }

    private void OnMouseDown()
    {
        if (isPickedUp) return;

        // 调用 HandManager 的新方法
        bool success = HandManager.Instance.AddPlantFromLoot(plantPrefab);

        if (success)
        {
            isPickedUp = true;
            Debug.Log($"[LootCard] 玩家拾取了 {plantPrefab.name}");

            // 播放拾取音效（如果有）
            // AudioManager.Instance.PlayClip(Config.seed);

            // 拾取后的视觉反馈：快速缩小并消失
            transform.DOKill();
            transform.DOScale(0, 0.2f).OnComplete(() => {
                Destroy(gameObject);
            });
        }
        else
        {
            Debug.Log("[LootCard] 手里已经有植物了，无法拾取。");
        }
    }
}