using UnityEngine;

public class SubObjectOffsetFixWithMotion : MonoBehaviour
{
    [Header("想修正的本地相对偏移")]
    public Vector3 fixedOffset = new Vector3(0f, 0.5f, 0f);

    private Vector3 lastLocalPos;

    void Start()
    {
        // 初始施加一次偏移
        transform.localPosition += fixedOffset;
        lastLocalPos = transform.localPosition;
    }

    void LateUpdate()
    {
        // 1. 获取这一帧动画产生的【相对位移增量】
        // (transform.localPosition 是 Animator 刚更新完的值)
        Vector3 animDelta = transform.localPosition - lastLocalPos;

        // 2. 在上一次正确的偏移位置上，加上动画的位移增量
        transform.localPosition = lastLocalPos + animDelta;

        // 3. 更新记录
        lastLocalPos = transform.localPosition;
    }
}