using UnityEngine;
using DG.Tweening;

public class Tablet : MonoBehaviour
{
    [Header("????")]
    public float floatHeight = 0.3f;
    public float floatDuration = 1.5f;
    public Ease floatEase = Ease.InOutSine;

    [Header("???")]
    public float spinSpeed = 360f;

    [Header("???")]
    public float flyDistance = 5f;
    public float flySpeed = 10f;
    public int damage = 20;

    public enum TabletState { Idle, Spin, Throw, Return }
    public TabletState CurrentState { get; private set; } = TabletState.Idle;

    private Vector3 restLocalPos;
    private Quaternion restLocalRot;
    private bool hasEnemy;
    private Tween floatTween;
    private Tween flyTween;
    private bool isThrowing;
    private Rigidbody2D rb;
    private BoxCollider2D myCollider;

    private void Awake()
    {
        restLocalPos = transform.localPosition;
        restLocalRot = transform.localRotation;
        myCollider = GetComponent<BoxCollider2D>();

        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.isKinematic = true;
            rb.simulated = true;
        }

        StartFloat();
    }

    private void Update()
    {
        if (hasEnemy)
            transform.Rotate(0, 0, -spinSpeed * Time.deltaTime);

        if (CurrentState == TabletState.Throw)
            CheckHit();
    }

    private void CheckHit()
    {
        if (myCollider == null) return;

        Bounds b = myCollider.bounds;
        Collider2D[] hits = Physics2D.OverlapBoxAll(b.center, b.size, 0f);

        foreach (var hit in hits)
        {
            if (!hit.CompareTag("Zombie")) continue;
            Zombie zombie = hit.GetComponent<Zombie>();
            if (zombie == null) continue;

            zombie.TakeDamage(damage);

            if (flyTween != null) { flyTween.Kill(); flyTween = null; }

            Vector3 worldRest = transform.parent != null
                ? transform.parent.TransformPoint(restLocalPos)
                : restLocalPos;

            isThrowing = false;
            FlyBack(worldRest);
            break;
        }
    }

    private void StartFloat()
    {
        if (isThrowing) return;

        CurrentState = hasEnemy ? TabletState.Spin : TabletState.Idle;

        if (floatTween != null) { floatTween.Kill(); floatTween = null; }

        if (!hasEnemy)
        {
            transform.localPosition = restLocalPos;
            transform.localRotation = restLocalRot;
            floatTween = transform.DOLocalMoveY(restLocalPos.y + floatHeight, floatDuration * 0.5f)
                .SetEase(floatEase)
                .OnComplete(() =>
                {
                    floatTween = transform.DOLocalMoveY(restLocalPos.y - floatHeight, floatDuration)
                        .SetEase(floatEase)
                        .SetLoops(-1, LoopType.Yoyo);
                });
        }
        else
        {
            transform.localPosition = restLocalPos;
        }
    }

    public void SetEnemy(bool enemy)
    {
        if (hasEnemy == enemy) return;
        hasEnemy = enemy;
        StartFloat();
    }

    public void Throw()
    {
        if (isThrowing) return;
        isThrowing = true;

        if (floatTween != null) { floatTween.Kill(); floatTween = null; }

        Vector3 worldRest = transform.parent != null
            ? transform.parent.TransformPoint(restLocalPos)
            : restLocalPos;

        transform.position = worldRest;

        float duration = flyDistance / flySpeed;
        Vector3 targetPos = worldRest + Vector3.right * flyDistance;

        flyTween = transform.DOMoveX(targetPos.x, duration)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                if (!isThrowing) return;
                FlyBack(worldRest);
            });

        CurrentState = TabletState.Throw;
    }

    private void FlyBack(Vector3 worldRest)
    {
        isThrowing = false;
        CurrentState = TabletState.Return;

        float duration = flyDistance / flySpeed * 0.6f;

        flyTween = transform.DOMove(worldRest, duration)
            .SetEase(Ease.InQuad)
            .OnComplete(() =>
            {
                transform.localPosition = restLocalPos;
                transform.localRotation = restLocalRot;
                CurrentState = hasEnemy ? TabletState.Spin : TabletState.Idle;
            });
    }

    private void OnDestroy()
    {
        if (floatTween != null) { floatTween.Kill(); floatTween = null; }
        if (flyTween != null) { flyTween.Kill(); flyTween = null; }
        DOTween.Kill(transform);
    }
}
