using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 负责 travel 僵尸的 y 方向位移（从当前位置平滑移动到目标行 Cell 的 y）
/// 不修改 x 方向移动（由 Zombie 脚本负责）
/// 与 TTH 一致：目标位置按场景 Cell 的 row 查询 y 坐标，而非硬编码数值偏移
/// </summary>
public class yMove : MonoBehaviour
{
    [Tooltip("位移持续时间（秒）")]
    public float moveDuration = 1f;

    [Tooltip("目标行号（按场景 Cell 的 row 查找目标 y 坐标）")]
    public int targetRow = 0;

    // 目标行 cell 列表（运行时自动收集场景 Cell，prefab 无法保存场景引用）
    private List<Cell> targetCells = new List<Cell>();

    private Vector3 startPos;
    private Vector3 targetPos;
    private float elapsed = 0f;
    private bool moving = false;

    public void Start()//测试y轴位移
    {
        BeginMove();
    }

    // 在脚本添加后通过 BeginMove() 启动位移
    public void BeginMove()
    {
        CollectTargetCellsIfNeeded();

        startPos = transform.position;
        targetPos = startPos;
        targetPos.y = GetTargetY();
        elapsed = 0f;
        moving = true;
    }

    /// <summary>
    /// 从场景中收集所有 Cell，按目标行号查找对应的 y 坐标；
    /// 找不到对应行时回退到当前 y（不移动）
    /// </summary>
    private float GetTargetY()
    {
        foreach (var cell in targetCells)
        {
            if (cell != null && cell.row == targetRow)
            {
                return cell.transform.position.y;
            }
        }
        Debug.LogWarning($"[yMove] 未找到 row={targetRow} 的 Cell，保持当前 y 不动");
        return startPos.y;
    }

    private void CollectTargetCellsIfNeeded()
    {
        if (targetCells.Count > 0) return;
        Cell[] cells = FindObjectsByType<Cell>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        targetCells = new List<Cell>(cells);
    }

    void Update()
    {
        if (!moving) return;

        elapsed += Time.deltaTime;
        float t = moveDuration > 0f ? Mathf.Clamp01(elapsed / moveDuration) : 1f;

        // 只平滑修改 y 坐标，不影响 x（由 Zombie 控制）与 z
        float newY = Mathf.Lerp(startPos.y, targetPos.y, t);
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        if (t >= 1f)
        {
            moving = false;
        }
    }
}
