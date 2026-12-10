using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallNut : Plant
{
    [Header("部件设置")]
    public SpriteRenderer targetRenderer;   // 要切换贴图的 SpriteRenderer（子物体部件上）
    public Sprite sprite1;                  // 默认贴图（满血）
    public Sprite sprite2;                  // first 贴图（中等血量）
    public Sprite sprite3;                  // second 贴图（低血量）

    private Animator anim;

    private void Start()
    {
        TransitionToDisable();
        anim = GetComponent<Animator>();

        // 初始设为 sprite1
        if (targetRenderer != null && sprite1 != null)
            targetRenderer.sprite = sprite1;

        Debug.Log($"当前HP:{HP}, Animator状态:{anim != null}");
    }

    public void Update()
    {
        if (targetRenderer == null) return;

        if (HP > 2666)
        {
            // 满血：sprite1
            targetRenderer.sprite = sprite1;
        }
        else if (HP > 1333)
        {
            // 中等血量：sprite2
            targetRenderer.sprite = sprite2;
        }
        else
        {
            // 低血量：sprite3
            targetRenderer.sprite = sprite3;
        }
    }
}
