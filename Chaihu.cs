// FlowerPlant.cs（挂到植物根对象）
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;  // 抛物线用 DOTween（推荐自然弧线）

public class FlowerPlant : Plant  // 继承你的 Plant 基类
{
    [Header("攻击设置")]
    public Transform shootPoint;        // 发射中心 Transform（拖入植物子对象）
    public GameObject[] flowerPrefabs;  // 正好拖入9个普通花 Prefab（顺序对应发射顺序）
    public GameObject[] fireFlowerPrefabs; // 正好拖入9个燃烧花 Prefab

    public DetectZombie detectZombie;   // 拖入 Region 子对象的 DetectZombie（用于获取最近僵尸X）

    public float gridSize = 1f;         // 九宫格间距（调参匹配你的9格视觉）
    public float shootDelay = 0.05f;    // 每朵花发射间隔（错开，更动态）

    public float produceDuration = 5;
    private float produceTimer = 0;


    public GameObject sunPrefab;
    public float jumpMinDistance = 0.3f;
    public float jumpMaxDistance = 1;


    // 当前是否使用燃烧花模式
    private bool useFireFlowers = false;

    

    // Animation Event：在攻击动画合适帧调用（e.g., 花团绽放后）
    public void GenerateFlowers()
    {
        StartCoroutine(Spawn9Flowers());
    }

    private IEnumerator Spawn9Flowers()
    {
        if (shootPoint == null)
        {
            Debug.LogError("[FlowerPlant] shootPoint 未拖入！");
            yield break;
        }

        if (detectZombie == null)
        {
            Debug.LogError("[FlowerPlant] detectZombie 未拖入！");
            yield break;
        }

        // 获取当前检测区内最近僵尸的 X（作为九宫格中心）
        List<Zombie> zombies = GetCurrentZombies();
        if (zombies.Count == 0)
        {
            Debug.Log("[FlowerPlant] 检测区无僵尸，取消攻击");
            yield break;
        }

        float centerX = GetClosestZombieX(zombies);
        float baseY = transform.position.y;

        // 九宫格偏移
        Vector2[] offsets = {
            new Vector2(-gridSize, gridSize), new Vector2(0, gridSize), new Vector2(gridSize, gridSize),
            new Vector2(-gridSize, 0),       new Vector2(0, 0),        new Vector2(gridSize, 0),
            new Vector2(-gridSize, -gridSize), new Vector2(0, -gridSize), new Vector2(gridSize, -gridSize)
        };

        // 根据模式选择 Prefab 数组
        GameObject[] currentPrefabs = useFireFlowers ? fireFlowerPrefabs : flowerPrefabs;

        for (int i = 0; i < 9; i++)
        {
            if (i >= currentPrefabs.Length)
            {
                Debug.LogWarning("[FlowerPlant] 当前花 Prefab 数组不足9个，第 " + i + " 朵花未生成");
                break;
            }

            // 发射位置：shootPoint ±0.2 X/Y 随机散布
            Vector3 randomOffset = new Vector3(
                Random.Range(-0.2f, 0.2f),
                Random.Range(-0.2f, 0.2f),
                0f
            );
            Vector3 startPos = shootPoint.position + randomOffset;

            // 落点
            Vector3 targetPos = new Vector3(centerX + offsets[i].x, baseY + offsets[i].y, 0);

            GameObject flower = Instantiate(currentPrefabs[i], startPos, Quaternion.identity);

            ChaihuPetals ch = flower.GetComponent<ChaihuPetals>();
            if (ch != null)
            {
                ch.SetTarget(targetPos);
            }
            else
            {
                Debug.LogError("[FlowerPlant] 花 Prefab 缺少 ChaihuPetals 脚本");
            }

            yield return new WaitForSeconds(shootDelay);
        }
    }

    // 获取当前检测区内僵尸
    private List<Zombie> GetCurrentZombies()
    {
        List<Zombie> zombies = new List<Zombie>();

        BoxCollider2D col = detectZombie.GetComponent<BoxCollider2D>();
        if (col == null) return zombies;

        // 直接以碰撞体本身做查询：自动处理 Region 的缩放/偏移，
        // 与 OnTriggerEnter2D 使用的检测框完全一致，避免远处僵尸查不到
        ContactFilter2D filter = new ContactFilter2D();
        filter.useTriggers = true;
        List<Collider2D> hits = new List<Collider2D>();
        col.Overlap(filter, hits);

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Zombie"))
            {
                Zombie z = hit.GetComponent<Zombie>();
                // 【修改处】：删除了 && z.pos_row == row
                // 现在只要僵尸碰到了 detectZombie 的碰撞框，就会被算作目标
                if (z != null)
                {
                    zombies.Add(z);
                }
            }
        }

        return zombies;
    }

    // 获取最近僵尸 X（最右）
    private float GetClosestZombieX(List<Zombie> zombies)
    {
        float closestX = float.MinValue;
        foreach (Zombie z in zombies)
        {
            if (z.transform.position.x > closestX)
            {
                closestX = z.transform.position.x;
            }
        }
        return closestX;
    }

    // 外部调用：切换到燃烧花模式
    public void SwitchToFireFlowers()
    {
        useFireFlowers = true;
        Debug.Log("[FlowerPlant] 已切换到燃烧花朵模式");
    }

    // 外部调用：切换回普通花模式
    public void SwitchToNormalFlowers()
    {
        useFireFlowers = false;
        Debug.Log("[FlowerPlant] 已切换到普通花朵模式");
    }



    //生产阳光
    protected override void EnableUpdate()
    {
        produceTimer += Time.deltaTime;

        if (produceTimer > produceDuration)
        {
            produceTimer = 0;
            //anim.SetTrigger("IsGlowing");
            ProduceSun();
        }
    }

    public void ProduceSun()
    {
        GameObject go = GameObject.Instantiate(sunPrefab, transform.position, Quaternion.identity);

        float distance = Random.Range(jumpMinDistance, jumpMaxDistance);
        distance = Random.Range(0, 2) < 1 ? -distance : distance;
        Vector3 position = transform.position;
        position.x += distance;

        go.GetComponent<SunAnim>().JumpTo(position);
    }
}