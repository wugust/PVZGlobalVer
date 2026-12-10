using DG.Tweening;
using UnityEngine;

public class LoseHead2D : MonoBehaviour
{
    [Header("抛射范围")]
    public Vector2 rangeMin = new Vector2(0.3f, -0.5f); // X轴有效，Y轴已固定
    public Vector2 rangeMax = new Vector2(1f, -1f);     // X轴有效，Y轴已固定
    public float duration = 0.8f;

    void Start()
    {
        Vector3 startPos = transform.position;

        // 修改后的目标落点计算
        Vector3 targetPos = new Vector3(
            startPos.x + Random.Range(rangeMin.x, rangeMax.x), // 保留X随机偏移
            startPos.y - 1.0f, // 固定向下0.2单位
            0
        );

        // 保留原始运动逻辑
        transform.DOMove(targetPos, duration)
            .SetEase(Ease.OutQuad);

        transform.DORotate(new Vector3(0, 0, Random.Range(-180f, 180f)), duration)
            .OnComplete(() => Destroy(gameObject));
    }
}
