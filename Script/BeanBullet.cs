using UnityEngine;

public class BeanBullet : MonoBehaviour
{
    [Header("基础设置")]
    public SpriteRenderer spriteRenderer;
    public float speed = 5f;
    public int atkValue = 20;

    [Header("捆绑设置")]
    public float vineChance = 0.1f;
    public Sprite vineSprite;
    public float stunDuration = 2f;
    public int damagePerSec = 5;

    private bool isVine;
    private BeanShooter ownerPlant;

    /// <summary> 
    /// 外部调用（如 BeanShooter）可通过此方法覆盖子弹参数
    /// </summary>
    public void Init(int atk, float spd, bool vine, Sprite vSprite, BeanShooter owner)
    {
        atkValue = atk;
        speed = spd;
        isVine = vine;
        if (vSprite != null) vineSprite = vSprite;
        ownerPlant = owner;
    }

    private void Start()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        // 如果 Init 未调用过（isVine 仍为 false），则根据 vineChance 随机决定
        if (!isVine)
            isVine = Random.value < vineChance;

        if (isVine && vineSprite != null && spriteRenderer != null)
            spriteRenderer.sprite = vineSprite;

        Destroy(gameObject, 10f);
    }

    private void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Zombie")) return;

        Zombie zombie = other.GetComponent<Zombie>();
        if (zombie == null) return;

        zombie.TakeDamage(atkValue);

        if (isVine)
            zombie.Bind(stunDuration, damagePerSec);

        Destroy(gameObject);
    }
}
