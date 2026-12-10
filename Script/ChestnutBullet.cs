using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ChestnutBullet : MonoBehaviour
{
    private Transform target;
    public int atkValue = 20;
    public GameObject BulletHitPrefab;
    public float flyTime = 1.0f;
    public float arcHeight = 1.5f;
    public float enableColliderPercent = 0.9f; // 轨迹进度超过80%时启用碰撞

    private Collider2D col;
    private Tween tween;
    private Vector3 startPos;
    private Vector3 lastTargetPos;
    private float t = 0f;
    public void SetTarget(Transform tgt)
    {
        target = tgt;
        startPos = transform.position;
        lastTargetPos = target != null ? target.position : startPos;

        col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        tween?.Kill();
        t = 0f;

        // 显式指定参数类型，避免编译器泛型推断到错误的重载
        tween = DOTween.To(() => t, (float x) => { t = x; UpdatePosition(); }, 1f, flyTime)
            .SetEase(Ease.Linear)
            .OnComplete(OnArrive);
    }

    private void UpdatePosition()
    {
        Vector3 endPos = target != null ? target.position : lastTargetPos;
        lastTargetPos = endPos;

        Vector3 basePos = Vector3.Lerp(startPos, endPos, t);
        float heightOffset = arcHeight * Mathf.Sin(Mathf.PI * t);
        basePos.y += heightOffset;
        transform.position = basePos;

        if (col != null)
        {
            col.enabled = (t >= enableColliderPercent);
        }
    }

    private void OnArrive()
    {
        Destroy(gameObject, 0.1f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Zombie")
        {
            Destroy(this.gameObject);
            collision.GetComponent<Zombie>().TakeDamage(atkValue);
            GameObject go = GameObject.Instantiate(BulletHitPrefab, transform.position, Quaternion.identity);
            Destroy(go, 1);
        }
    }


}
