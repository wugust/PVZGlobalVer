using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ShovelManager : MonoBehaviour, IPointerClickHandler
{
    public static ShovelManager Instance { get; private set; }

    [Header("组件引用")]
    public RectTransform shovelIcon;     // 铲子图片 RectTransform
    public RectTransform slotRect;       // 槽位父对象 RectTransform（ShovelPanel）

    private Vector2 iconOriginalAnchoredPos;
    private Transform iconOriginalParent;

    private bool isShovelActive = false;

    private void Awake()
    {
        Instance = this;

        if (shovelIcon == null || slotRect == null)
        {
            Debug.LogError("[ShovelManager] 引用缺失！");
            return;
        }

        iconOriginalParent = shovelIcon.parent;
        iconOriginalAnchoredPos = shovelIcon.anchoredPosition;

        Debug.Log("[ShovelManager] 初始化完成");
    }

    private void Update()
    {
        if (isShovelActive)
        {
            // Canvas 是 Screen Space - Camera，且带 CanvasScaler 缩放，
            // 不能用 Input.mousePosition（屏幕像素）直接赋值 position（世界坐标），
            // 需先做屏幕坐标 -> 世界坐标转换，否则铲子图标会跑到错误位置
            Canvas canvas = shovelIcon.GetComponentInParent<Canvas>();
            Camera eventCamera = canvas != null && canvas.renderMode == RenderMode.ScreenSpaceCamera
                ? canvas.worldCamera
                : null;

            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    shovelIcon, Input.mousePosition, eventCamera, out Vector3 worldPos))
            {
                shovelIcon.position = worldPos;
            }

            if (Input.GetMouseButtonDown(0))
            {
                TryRemovePlant();
            }

            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            {
                ReturnShovelToSlot();
            }
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!isShovelActive)
        {
            PickupShovel();
        }
    }

    private void PickupShovel()
    {
        isShovelActive = true;

        shovelIcon.SetParent(transform.root);  // 移到 Canvas 根
        shovelIcon.SetAsLastSibling();         // 最上层显示

        Debug.Log("[ShovelManager] 铲子拿起");
    }

    private void TryRemovePlant()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        // Plant LayerMask（确保只击中植物）
        int plantLayerMask = 1 << LayerMask.NameToLayer("Default");

        // 圈检测（半径调大，确保捕获叠加植物）
        float detectRadius = 0.5f;
        Collider2D[] hits = Physics2D.OverlapCircleAll(mouseWorldPos, detectRadius, plantLayerMask);

        Debug.Log($"[ShovelManager] 铲子检测击中 {hits.Length} 个植物 Collider");

        // 命中列表里可能混入其他植物的 Region（DetectZombie 的巨型 BoxCollider2D 会向右延伸到 x=13），
        // 不能只取 hits[0]——若先命中 Region，其上没有 Plant 组件（GetComponent 不向上查找）会导致铲不掉；
        // 遍历所有命中，用 GetComponentInParent 兼容 Region 是植物子物体的情况，
        // 并取距离鼠标最近的那个植物，避免铲到 Region 所属的其它植物。
        Plant best = null;
        float bestDist = float.MaxValue;
        foreach (Collider2D col in hits)
        {
            Plant plant = col.GetComponentInParent<Plant>();
            if (plant == null) continue;

            float dist = Vector2.Distance(plant.transform.position, mouseWorldPos);
            if (dist < bestDist)
            {
                bestDist = dist;
                best = plant;
            }
        }

        if (best != null)
        {
            Destroy(best.gameObject);
            ReturnShovelToSlot();
        }
        else
        {
            Debug.Log("[ShovelManager] 未击中任何植物，返回槽位");
            ReturnShovelToSlot();
        }
    }

    public void ReturnShovelToSlot()
    {
        if (!isShovelActive) return;

        isShovelActive = false;

        shovelIcon.SetParent(iconOriginalParent);     // 回到槽位父对象
        shovelIcon.anchoredPosition = iconOriginalAnchoredPos;
        shovelIcon.SetAsLastSibling();                // 【关键】在槽位内放到最上层，盖住背景！

        Debug.Log("[ShovelManager] 铲子返回槽位（已调整层级在上）");
    }
}