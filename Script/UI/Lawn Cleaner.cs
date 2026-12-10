using UnityEngine;

[RequireComponent(typeof(BoxCollider2D), typeof(Rigidbody2D))]
public class LawnCleaner : MonoBehaviour
{
    [Header("³ý²Ý»úÉèÖÃ")]
    public float moveSpeed = 8f;
    public int damage = 2000;
    public Animator anim;

    private bool isMoving = false;
    private Rigidbody2D rb;

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
        anim = GetComponent<Animator>();

        rb = GetComponent<Rigidbody2D>();
        rb.isKinematic = true;
        rb.simulated = true;

        if (anim != null)
            anim.enabled = false;
    }

    private void FixedUpdate()
    {
        if (isMoving)
            rb.MovePosition(rb.position + Vector2.right * moveSpeed * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Zombie"))
        {
            Zombie zombie = other.GetComponent<Zombie>();
            if (zombie != null)
                zombie.TakeDamage(damage);

            if (!isMoving)
            {
                isMoving = true;
                if (anim != null)
                    anim.enabled = true;
            }
        }
    }
}
