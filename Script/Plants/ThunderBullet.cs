using UnityEngine;

public class ThunderBullet : MonoBehaviour
{
    public float speed = 5f;
    public int damage = 50;

    private void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Zombie")) return;

        Zombie zombie = other.GetComponent<Zombie>();
        if (zombie == null) return;

        // 检测是否为雷电法王
        Thunderbolt tb = other.GetComponent<Thunderbolt>();
        if (tb != null && tb.isOtto)
        {
            tb.DropOtto();
            zombie.TakeDamage(250);
            return;
        }

        // 普通僵尸：每次碰撞造成 damage 伤害，不销毁
        zombie.TakeDamage(damage);
    }
}
