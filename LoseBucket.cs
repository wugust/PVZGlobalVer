// LoseBucket.cs（挂到 Bucket Prefab）
using DG.Tweening;
using UnityEngine;

public class LoseBucket : MonoBehaviour
{
    [Header("抛射范围")]
    public Vector2 rangeMin = new Vector2(0.3f, -0.5f);
    public Vector2 rangeMax = new Vector2(1f, -1f);
    public float duration = 0.8f;

    [Header("落地后行为")]
    public bool enablePickupOnLand = true;  // 落地后启用点击脚本

    private void Start()
    {
        Vector3 startPos = transform.position;

        Vector3 targetPos = new Vector3(
            startPos.x + Random.Range(rangeMin.x, rangeMax.x),
            startPos.y - 1.0f,
            0
        );

        transform.DOMove(targetPos, duration)
            .SetEase(Ease.OutQuad);

        transform.DORotate(new Vector3(0, 0, Random.Range(-180f, 180f)), duration)
            .OnComplete(() =>
            {
                // 落地后启用点击脚本
                if (enablePickupOnLand)
                {
                    BucketPickup pickup = gameObject.AddComponent<BucketPickup>();
                    // 可选：加 Collider 如果没有
                    BoxCollider2D col = GetComponent<BoxCollider2D>();
                    if (col == null)
                    {
                        col = gameObject.AddComponent<BoxCollider2D>();
                        col.isTrigger = true;
                    }
                    col.enabled = true;
                }
            });
    }
}