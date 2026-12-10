using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Iron : MonoBehaviour
{
    public static Iron Instance { get; private set; }
    public float moveDuration = 1;
    public int point = 25;

    private BoxCollider2D boxCollider;
    private bool isPickedUp = false;

    private void Awake()
    {
        Instance = this;

        boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider == null)
        {
            Debug.LogError("[Iron] 未找到 BoxCollider2D！");
        }
    }
    // Start is called before the first frame update
    private void Start()
    {
        transform.localScale = Vector3.zero;
        transform.DOScale(Vector3.one, moveDuration).SetEase(Ease.OutBack);
    }

    private void Update()
    {
        if (isPickedUp)
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldPos.z = transform.position.z;
            transform.position = mouseWorldPos;

            if (Input.GetMouseButtonDown(0))
            {
                TryPlaceOnFlowerPlant();
            }

            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            {
                CancelIron();
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                TryPickupIron();
            }
        }
    }

    public void LinearTo(Vector3 targetPos)
    {
        transform.DOMove(targetPos, moveDuration);
    }
    public void JumpTo(Vector3 targetPos)
    {
        targetPos.z = -1;
        Vector3 centerPos = (transform.position + targetPos) / 2;
        float distance = Vector3.Distance(transform.position, targetPos);

        centerPos.y += (distance / 2);

        transform.DOPath(new Vector3[] { transform.position, centerPos, targetPos },
            moveDuration, PathType.CatmullRom).SetEase(Ease.OutQuad);

    }


    private void TryPickupIron()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, 0.1f);

        if (hit.collider != null && hit.collider.gameObject == gameObject)
        {
            PickupIron();
        }
    }

    private void PickupIron()
    {
        isPickedUp = true;

        // 关闭碰撞体（保证能点击下面的植物）
        if (boxCollider != null)
        {
            boxCollider.enabled = false;
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = new Color(1f, 1f, 1f, 0.7f);

        Debug.Log("[Iron] Iron 被拿起，跟随鼠标（碰撞体关闭）");
    }

    // 点击柴胡植物本身触发燃烧
    // Iron.cs（修改 TryPlaceOn... 支持点击 DavidZombie）
    private void TryPlaceOnFlowerPlant()  // 方法名可改成 TryPlaceOnTarget，或分两个方法
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        float detectRadius = 0.6f;
        Collider2D[] hits = Physics2D.OverlapCircleAll(mouseWorldPos, detectRadius);

        foreach (Collider2D hit in hits)
        {
            // 原柴胡植物交互
            FlowerPlant plant = hit.GetComponent<FlowerPlant>();
            
        if (plant != null)
            {
                Animator anim = plant.GetComponent<Animator>();
                if (anim != null)
                {
                    anim.SetBool("fire", true);
                }

                plant.SwitchToFireFlowers();

                Debug.Log("[Iron] 成功点击柴胡植物，激活燃烧模式");

                DestroyIron();
                return;
            }

            // 【新增】DavidZombie 交互
            DavidZombie david = hit.GetComponent<DavidZombie>();
            if (david != null)
            {
                david.ApplyIronEffect();

                Debug.Log("[Iron] 成功点击 DavidZombie，使其丧失攻击能力并罚站");

                DestroyIron();
                return;
            }
        }

        CancelIron();
    }

    private void CancelIron()
    {
        Debug.Log("[Iron] Iron 取消");
        DestroyIron();
    }

    private void DestroyIron()
    {
        transform.DOScale(0f, 0.3f).OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }

}
