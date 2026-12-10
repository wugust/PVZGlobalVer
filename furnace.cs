using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Furnace : MonoBehaviour
{
    public Animator anim;
    public Transform ironPoint;

    public GameObject ironPrefab;
    public float jumpMinDistance = 0.3f;
    public float jumpMaxDistance = 1f;
    public float produceDuration = 50f;  // ԭ�У�������
    private float produceTimer = 0f;

    // ������������ Iron ������Bucket �ۼƣ�
    private int extraIronCount = 0;

    // ���ı�־����ֹ�ظ�����/ȡ������
    private bool subscribedToPrepare = false;

    private void Start()
    {
        anim = GetComponent<Animator>();
        anim.SetBool("isWorking", false);
    }

    private void OnEnable()
    {
        TrySubscribeToPrepare();
    }

    private void OnDisable()
    {
        TryUnsubscribeFromPrepare();
    }

    private void TrySubscribeToPrepare()
    {
        if (subscribedToPrepare) return;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPrepareComplete += IsWorking;
            subscribedToPrepare = true;
        }
        else
        {
            // �ȴ� GameManager ʵ���������ٶ���
            StartCoroutine(WaitForGameManagerAndSubscribe());
        }
    }

    private IEnumerator WaitForGameManagerAndSubscribe()
    {
        while (GameManager.Instance == null)
        {
            yield return null;
        }
        if (!subscribedToPrepare)
        {
            GameManager.Instance.OnPrepareComplete += IsWorking;
            subscribedToPrepare = true;
        }
    }

    private void TryUnsubscribeFromPrepare()
    {
        if (!subscribedToPrepare) return;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPrepareComplete -= IsWorking;
        }
        subscribedToPrepare = false;
    }

    public void IsWorking()
    {
        // ��ֹ�ظ����õ��¶�� InvokeRepeating
        if (anim != null) anim.SetBool("isWorking", true);

        // ����Ѿ��������У��Ͳ��ظ����� InvokeRepeating
        if (!IsInvoking("ProduceIron"))
        {
            InvokeRepeating("ProduceIron", produceDuration, produceDuration);
        }
    }

    public void StopWorking()
    {
        if (anim != null) anim.SetBool("isWorking", false);
        CancelInvoke("ProduceIron");
    }

    // ���������ⲿ���ã�Bucket �������Ӷ��� Iron
    public void AddExtraIron()
    {
        extraIronCount++;
        Debug.Log($"[Furnace] ���� Iron ���� +1���ܶ��⣺{extraIronCount}");
    }

    private void ProduceIron()
    {
        int totalProduce = 1 + extraIronCount;  // ����1 + ����
        extraIronCount = 0;                     // ���������㣨�´������ۼƣ�

        Debug.Log($"[Furnace] �������� {totalProduce} �� Iron������ {totalProduce - 1}��");

        Vector3 spawnPos = ironPoint != null ? ironPoint.position : transform.position;

        for (int i = 0; i < totalProduce; i++)
        {
            GameObject go = Instantiate(ironPrefab, spawnPos, Quaternion.identity);

            float distance = Random.Range(jumpMinDistance, jumpMaxDistance);
            Vector3 position = spawnPos;
            position.x += Mathf.Abs(distance);

            // ����һ�㷢�䣨�Ӿ����ã�
            Iron iron = go.GetComponent<Iron>();
            if (iron != null)
            {
                DOTween.Sequence()
                    .AppendInterval(i * 0.2f)  // ÿ0.2s һ��
                    .AppendCallback(() => iron.JumpTo(position));
            }
        }
    }
}