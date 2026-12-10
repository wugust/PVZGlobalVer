using UnityEngine;
using System.Collections;

public class HitFlash2D : MonoBehaviour
{
    [Header("…¡∞◊…Ë÷√")]
    [SerializeField] float flashDuration = 0.15f;
    [SerializeField] float flashHighlight = 3f;

    SpriteRenderer spriteRenderer;
    Material material;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        material = spriteRenderer.material;
    }

    public void PlayHitFlash()
    {
        if (!gameObject.activeInHierarchy) return;
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        material.SetFloat("_Highlight", flashHighlight);

        yield return new WaitForSeconds(flashDuration);

        material.SetFloat("_Highlight", 1f);
    }
}