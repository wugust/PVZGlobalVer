using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TTH : Zombie
{
    public GameObject TheTwo ;
    public Transform SP1;
    public Transform SP2;

    private GameObject theTwo1;
    private GameObject theTwo2;
    public float tagetRow = 2;

    // 目标行物体：prefab 无法保存对场景物体的引用，因此不拖入时会在 Start 自动按行收集。
    // 若想手动指定，请在场景里对 TTH 的实例（非 prefab）拖入
    [Header("目标行物体（可留空：运行时自动按行收集场景 Cell）")]
    public List<GameObject> targetCells = new List<GameObject>();

    public bool haveHand = true;
    public GameObject zombieHandPrefab;

    void Start()
    {
        if (TheTwo != null && SP1 != null)
        {
            theTwo1 = Instantiate(TheTwo, SP1.position, SP1.rotation);
        }
        if (TheTwo != null && SP2 != null)
        {
            theTwo2 = Instantiate(TheTwo, SP2.position, SP2.rotation);
        }

        // 初始化 Start 基础字段
        rgd = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        currentHP = HP;

        // 目标行物体未拖入时，运行时自动按行收集场景 Cell（prefab 无法保存场景引用）
        if (targetCells == null || targetCells.Count == 0)
        {
            CollectTargetCells();
        }

        PickRandomRow();
    }

    /// <summary>
    /// 从场景中收集每行一个 Cell 作为目标行物体（每行取第一个 Cell 的 transform）
    /// </summary>
    private void CollectTargetCells()
    {
        targetCells = new List<GameObject>();
        Cell[] cells = FindObjectsByType<Cell>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        var grouped = cells.GroupBy(c => c.row).OrderBy(g => g.Key);
        foreach (var g in grouped)
        {
            targetCells.Add(g.First().gameObject);
        }
        Debug.Log($"[TTH] 自动收集到 {targetCells.Count} 行目标 Cell");
    }

    // 换行逻辑：把本体与两个 TheTwo 子物体移动到目标行
    // x 保持不变，子物体放在 x+1、x+2 的位置
    // 目标行由 PickRandomRow 随机选 targetCells 中的一个物体，取其 y 坐标传入
    public void TransToY(float targetY)
    {
        // 本体先瞬移到目标行
        float baseX = transform.position.x;
        float z = transform.position.z;
        Vector3 selfPos = new Vector3(baseX, targetY, z);
        transform.position = selfPos;
        if (rgd != null)
        {
            rgd.position = new Vector2(selfPos.x, selfPos.y);
            rgd.velocity = Vector2.zero;
        }

        // 子物体延迟到 FixedUpdate 后再传，确保 Start 里 rgd 赋值完成
        StartCoroutine(TransChildrenNextFixedUpdate(baseX, targetY));
    }

    private IEnumerator TransChildrenNextFixedUpdate(float baseX, float targetY)
    {
        // 等一帧物理更新，确保 Start() 里 rgd = GetComponent<Rigidbody2D>() 已执行
        yield return new WaitForFixedUpdate();

        // 子物体 1
        if (theTwo1 != null)
        {
            Vector2 targetPos1 = new Vector2(baseX + 1f, targetY);
            var z1 = theTwo1.GetComponent<Zombie>();
            if (z1 != null)
            {
                z1.TeleportTo(targetPos1);
                z1.pos_row = this.pos_row; // 同步行信息
            }
            else
            {
                var rb1 = theTwo1.GetComponent<Rigidbody2D>();
                if (rb1 != null) rb1.position = targetPos1;
                theTwo1.transform.position = new Vector3(targetPos1.x, targetPos1.y, theTwo1.transform.position.z);
            }
        }

        // ????2
        if (theTwo2 != null)
        {
            Vector2 targetPos2 = new Vector2(baseX + 2f, targetY);
            var z2 = theTwo2.GetComponent<Zombie>();
            if (z2 != null)
            {
                z2.TeleportTo(targetPos2);
                z2.pos_row = this.pos_row;
            }
            else
            {
                var rb2 = theTwo2.GetComponent<Rigidbody2D>();
                if (rb2 != null) rb2.position = targetPos2;
                theTwo2.transform.position = new Vector3(targetPos2.x, targetPos2.y, theTwo2.transform.position.z);
            }
        }
    }

    public void Touming()
    {
        anim.SetTrigger("Touming");
        TransToY(tagetRow);
        SetCollidersEnabled(true); // 透明化后启用碰撞体
    }

    public void PickRandomRow()
    {
        if (targetCells == null || targetCells.Count == 0)
        {
            Debug.LogWarning("[TTH] targetCells 列表为空，无法随机选行");
            return;
        }

        // 从列表随机选一个物体，取其 y 坐标作为目标行
        GameObject target = targetCells[Random.Range(0, targetCells.Count)];
        tagetRow = target.transform.position.y;
        Debug.Log("Taget row is " + tagetRow);
    }


    // 移动逻辑
    void MoveUpdate()
    {
        rgd.MovePosition(rgd.position + Vector2.left * moveSpeed * Time.deltaTime);
    }

    void EatUpdate()
    {
        atkTimer += Time.deltaTime;
        if (atkTimer > atkDuration && currentEatPlant != null)
        {
            currentEatPlant.TakeDamage(atkValue);
            atkTimer = 0;
        }
    }
    void Update()
    {
        switch (zombieState)
        {
            case ZombieState.Move:
                MoveUpdate();
                break;
            case ZombieState.Eat:
                EatUpdate();
                break;
            case ZombieState.Die:
                break;
            default:
                break;
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Plant")
        {
            anim.SetBool("Eating", true);
            TransitionToEat();
            currentEatPlant = collision.GetComponent<Plant>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Plant")
        {
            anim.SetBool("Eating", false);
            zombieState = ZombieState.Move;
            currentEatPlant = null;
        }
    }

    public override void TakeDamage(int damage)
    {
        if (currentHP <= 0) return;
        this.currentHP -= damage;
        if (currentHP <= 0)
        {
            currentHP = -1;
            Dead();
        }

        float hpPercent = currentHP * 1f / HP;
        if ((hpPercent <= .5f && haveHand))
        {
            GameObject go = GameObject.Instantiate(zombieHandPrefab, transform.position, Quaternion.identity);
            Destroy(go, 2);
            haveHand = false;
            Debug.Log("losehand");
            anim.SetTrigger("Hand");
        }

        if (hpPercent <= .3f && haveHead)
        {
            haveHead = false;
            GameObject go = GameObject.Instantiate(zombieHeadPrefab, transform.position, Quaternion.identity);
            Destroy(go, 2);
            anim.SetTrigger("Head");
            atkValue = 0;
        }

    }

    public override void Dizzy(float duration)
    {
        StartCoroutine(DizzyCoroutine(duration));
        Debug.Log("StartCoroutine");
    }
    private IEnumerator DizzyCoroutine(float duration)
    {
        float originalSpeed = moveSpeed;
        int originAtk = atkValue;
        GameObject dizzyEffect = null;

        moveSpeed = 0;
        if (anim != null)
        {
            anim.speed = 0; // 暂停动画
            atkValue = 0;
            // 生成眩晕特效 DizzyPrefab
            if (DizzyPrefab != null)
            {
                dizzyEffect = Instantiate(DizzyPrefab, DizzyTrans.position, Quaternion.identity, DizzyTrans);
            }
        }

        yield return new WaitForSeconds(duration);

        moveSpeed = originalSpeed;
        if (anim != null)
        {
            anim.speed = 1; // 恢复动画速度
            atkValue = originAtk;
            // 销毁眩晕特效
            if (dizzyEffect != null)
            {
                Destroy(dizzyEffect);
            }
        }
    }

    private IEnumerator DelayedDeadCoroutine(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        // 延迟死亡：掉手/掉头后调用 Dead，避免 atkValue 已为 0 导致异常
        Dead();

    }

    public void SetCollidersEnabled(bool enabled)// true 启用碰撞体，false 禁用
    {
        // 关闭自身碰撞体
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = enabled;

    }

    public void CloseBox()
    {
        SetCollidersEnabled(false);
    }
}
