using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class SunAnim : MonoBehaviour
{
    public float moveDuration = 1;
    public int point = 25;
    public float targetScale = 1f;

    private void Start()
    {
        transform.localScale = Vector3.zero;
        Vector3 target = new Vector3(targetScale, targetScale, targetScale);
        transform.DOScale(target, moveDuration).SetEase(Ease.OutBack);
    }

    public void LinearTo(Vector3 targetPos)
    {
        transform.DOMove(targetPos, moveDuration);
    }
    public void JumpTo(Vector3 targetPos)
    {
        targetPos.z = -1;
        Vector3 centerPos = (transform.position + targetPos) / 2;
        float distance = Vector3.Distance(transform.position, targetPos);

        centerPos.y += (distance / 2);

        transform.DOPath(new Vector3[] { transform.position,centerPos,targetPos },
            moveDuration, PathType.CatmullRom).SetEase(Ease.OutQuad);
        
    }

    void OnMouseDown ()
    {
        print("SunAnim OnMouseDown");
        AudioManager.Instance.PlayClip(Config.points);

        // 固定飞向指定位置（x=-9.31, y=6.5），保持当前 z 不变，到达终点后消失并加阳光
        Vector3 targetPos = new Vector3(-9.31f, 6.5f, transform.position.z);
        transform.DOMove(targetPos, moveDuration).SetEase(Ease.OutQuad).OnComplete(
            () =>
            {
                Destroy(this.gameObject);
                SunManager.Instane.AddSun(point);
            }
            );
    }
    

}
