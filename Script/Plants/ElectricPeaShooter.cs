  using UnityEngine;

/// <summary>
/// 电能豌豆（紫卡植物）：需种植在豌豆射手身上，替换豌豆射手。
/// 发射电击子弹，对雷电法王有克制效果。
/// </summary>
public class ElectricPeaShooter : Peashooter
{
    [Header("电击设置")]
    public GameObject ElecPeaBullet;            // 电击子弹预制体
    public int electricAtkValue = 40;
    public float electricBulletSpeed = 6f;

    private void Start()
    {
        TransitionToDisable();
        isPurplePlant = true;
        atkValue = electricAtkValue;
        bulletSpeed = electricBulletSpeed;
    }

    protected override void Shoot()
    {
        if (shootPointTransform == null) return;
        Instantiate(ElecPeaBullet, shootPointTransform.position, Quaternion.identity);
    }
}
