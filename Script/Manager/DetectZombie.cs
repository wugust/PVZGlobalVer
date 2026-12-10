using System.Collections.Generic;
using UnityEngine;

public class DetectZombie : MonoBehaviour
{
    public GameObject myPlant;  // 拖入植物根对象（或 GetComponentInParent<Plant>()）

    // 假设你的 Region Collider 是 BoxCollider2D（常见）
    private BoxCollider2D myCollider;

    private HashSet<Collider2D> currentZombies = new HashSet<Collider2D>();

    private bool hasDidao = false;
    private bool hasNormal = false;
    private int zombieNum = 0;

    private float originalColliderHeight;
    private Vector2 originalOffset;

    private void Awake()
    {
        myCollider = GetComponent<BoxCollider2D>();
        if (myCollider == null)
        {
            Debug.LogError("[DetectZombie] 未找到 BoxCollider2D！");
        }
        else
        {
            // 保存编辑器预设的原始高度和偏移，用于后续抵消父物体缩放
            originalColliderHeight = myCollider.size.y;
            originalOffset = myCollider.offset;
        }
    }

    // 设置检测区域大小（会自动抵消父物体Plant的Scale影响）
    public void SetRegion()
    {
        float rightEdge = 13f; // 取最右侧的x坐标                 !!!////此坐标为相对植物坐标
        float leftEdge = myPlant.transform.position.x;

        float desiredWidth = rightEdge - leftEdge;

        // 用 lossyScale 逆向补偿：无论父物体如何缩放，碰撞体世界空间尺寸保持不变
        Vector3 scale = transform.lossyScale;

        myCollider.size = new Vector2(
            desiredWidth / scale.x,
            originalColliderHeight / scale.y
        );
        myCollider.offset = new Vector2(
            desiredWidth / (2f * scale.x),
            originalOffset.y / scale.y
        );
        myCollider.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Zombie")
        {
            if (zombieNum == 0)
            {
                myPlant.GetComponent<Animator>().SetBool("enemy", true);
            }
            zombieNum++;
            Debug.Log("zombieNum: " + zombieNum);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Zombie")
        {
            zombieNum--;
            if (zombieNum == 0)
            {
                myPlant.GetComponent<Animator>().SetBool("enemy", false);

            }
        }
    }

    private bool IsValidZombie(Collider2D col)
    {
        if (col == null || !col.CompareTag("Zombie")) return false;

        Zombie zombie = col.GetComponent<Zombie>();
        if (zombie == null) return false;

        Plant plant = myPlant.GetComponent<Plant>();
        return zombie.pos_row == plant.row;
    }

    private void UpdateAttackState()
    {
        bool newHasDidao = false;
        bool newHasNormal = false;

        foreach (Collider2D col in currentZombies)
        {
            Zombie zombie = col.GetComponent<Zombie>();
            if (zombie != null)
            {
                if (zombie.Didao)
                {
                    newHasDidao = true;
                }
                else
                {
                    newHasNormal = true;
                }
            }
        }

        Animator anim = myPlant.GetComponent<Animator>();

        if (newHasDidao != hasDidao)
        {
            hasDidao = newHasDidao;
            anim.SetBool("Didao", hasDidao);
        }

        bool shouldEnemy = newHasNormal && !newHasDidao;
        if (shouldEnemy != anim.GetBool("enemy"))
        {
            anim.SetBool("enemy", shouldEnemy);
        }

        hasNormal = newHasNormal;
    }

    // 可选：僵尸死亡移除（防 bug）
    // 在 Zombie Die() 加：GetComponentInParent<DetectZombie>()?.RemoveZombie(this);
    public void RemoveZombie(Zombie zombie)
    {
        Collider2D col = zombie.GetComponent<Collider2D>();
        if (col != null && currentZombies.Contains(col))
        {
            currentZombies.Remove(col);
            UpdateAttackState();
        }
    }
}