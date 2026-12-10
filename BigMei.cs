using UnityEngine;
using DG.Tweening;

public class BigMei : MonoBehaviour
{
    public int atkValue = 100;
    public float rotateSpeed = 360f;
    public float flySpeed = 5f;
    public GameObject petalPrefab;

    private Transform target;
    private bool isHit = false;

    public void Init(Transform targetZombie)
    {
        target = targetZombie;
    }

    void Update()
    {
        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);

        if (target != null && !isHit)
        {
            transform.position = Vector3.MoveTowards(transform.position, target.position, flySpeed * Time.deltaTime);
        }
        else if (target == null && !isHit)
        {
            transform.Translate(Vector3.left * flySpeed * Time.deltaTime, Space.World);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Zombie")
        {
            Destroy(this.gameObject);
            collision.GetComponent<Zombie>().TakeDamage(atkValue);
            Split();
        }
    }

    void Split()
    {
        float baseAngle = 0;
        for (int i = 0; i < 5; i++)
        {
            float angle = baseAngle + (i * 72f);
            Quaternion rotation = Quaternion.Euler(0, 0, angle);
            Instantiate(petalPrefab, transform.position, rotation);
        }
    }
}