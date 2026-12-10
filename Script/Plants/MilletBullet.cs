using System.Collections;
using UnityEngine;
using DG.Tweening;

public class MilletBullet : MonoBehaviour
{
    private Vector3 targetPos;
    private int atkValue;
    private float speed;
    private float arcHeight;
    private Collider2D myCollider;

    public void Init(Vector3 target, int atk, float spd, float arc)
    {
        targetPos = target;
        atkValue = atk;
        speed = spd;
        arcHeight = arc;
    }

    private void Start()
    {
        myCollider = GetComponent<Collider2D>();
        if (myCollider != null)
            myCollider.enabled = false;

        float distance = Vector2.Distance(transform.position, targetPos);
        float duration = distance / speed;

        float enableDelay = Mathf.Max(0f, duration - 0.1f);
        if (enableDelay > 0f)
            StartCoroutine(EnableColliderRoutine(enableDelay));
        else if (myCollider != null)
            myCollider.enabled = true;

        transform.DOJump(targetPos, arcHeight, 1, duration)
            .SetEase(Ease.Linear)
            .OnComplete(() => Destroy(gameObject));

        Destroy(gameObject, duration + 0.5f);
    }

    private IEnumerator EnableColliderRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (myCollider != null)
            myCollider.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie"))
        {
            Zombie zombie = collision.GetComponent<Zombie>();
            if (zombie != null)
            {
                zombie.TakeDamage(atkValue);
                zombie.ApplyMilletMark(); // 小米标记系统在基类 Zombie，所有僵尸通用
            }
            Destroy(gameObject);
        }
    }
}