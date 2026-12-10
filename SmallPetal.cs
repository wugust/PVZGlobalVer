using UnityEngine;

public class BigMeiiPetal : MonoBehaviour
{
    public int atkValue = 40;
    public float speed = 5f;
    public float selfRotateSpeed = 360f;

    private void Start()
    {
        Destroy(gameObject, 10f);
    }

    void Update()
    {
        // 基于自身角度方向移动
        transform.Translate(Vector3.right * speed * Time.deltaTime, Space.Self);
        // 自转
        transform.Rotate(0, 0, selfRotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Zombie")
        {
            Destroy(gameObject);
            collision.GetComponent<Zombie>().TakeDamage(atkValue);
        }
    }
}
