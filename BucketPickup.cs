// BucketPickup.cs����̬���ӻ�Ԥ�ҵ� Bucket Prefab��
using DG.Tweening;
using UnityEngine;

public class BucketPickup : MonoBehaviour
{
    private bool isPickedUp = false;
    private BoxCollider2D boxCollider;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        if (isPickedUp)
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldPos.z = transform.position.z;
            transform.position = mouseWorldPos;

            if (Input.GetMouseButtonDown(0))
            {
                TryPlaceOnFurnace();
            }

            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            {
                CancelBucket();
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                TryPickupBucket();
            }
        }
    }

    private void TryPickupBucket()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, 0.1f);

        if (hit.collider != null && hit.collider.gameObject == gameObject)
        {
            PickupBucket();
        }
    }

    private void PickupBucket()
    {
        isPickedUp = true;

        // �ر���ײ�壨��֤�ܵ������� Furnace��
        if (boxCollider != null)
        {
            boxCollider.enabled = false;
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = new Color(1f, 1f, 1f, 0.7f);

        Debug.Log("[BucketPickup] Bucket �����𣬸������");
    }

    private void TryPlaceOnFurnace()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        float detectRadius = 0.6f;
        Collider2D[] hits = Physics2D.OverlapCircleAll(mouseWorldPos, detectRadius);

        foreach (Collider2D hit in hits)
        {
            Furnace furnaceScript = hit.GetComponent<Furnace>();
            if (furnaceScript != null)
            {
                // ���Ӷ��� Iron ����
                furnaceScript.AddExtraIron();

                Debug.Log("[BucketPickup] Bucket ���õ� Furnace������ Iron +1");

                DestroyBucket();
                return;
            }
        }

        CancelBucket();
    }

    private void CancelBucket()
    {
        Debug.Log("[BucketPickup] Bucket ȡ��");
        DestroyBucket();
    }

    private void DestroyBucket()
    {
        transform.DOScale(0f, 0.3f).OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }
}