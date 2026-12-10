using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectFar : MonoBehaviour
{
    public GameObject myPlant; // ���ڼ���ֲ������λ��
    public BoxCollider2D myCollider;

    // ֻά�����ݣ���ʬ�б���������롢�����ʬ
    private List<Transform> zombies = new List<Transform>();
    private float _minDist = float.MaxValue;
    private Transform _nearestZombie;

    // ֻ�����ԣ��� TaiCao ʹ��
    public int ZombieCount => zombies.Count;
    public float MinDist => _minDist;
    public Transform NearestZombie => _nearestZombie;

    void Start()
    {
        // ��ѡ����� Inspector δ�裬�ȴ� TaiCao ����
    }

    public void SetRegion()
    {
        // ����Ϊ������꣺��ⷶΧ 0 ~ 7.6���������꣩
        float detectionRange = 13f;
        float leftEdge = myPlant.transform.position.x;
        float s = detectionRange - leftEdge;
        myCollider.size = new Vector2(s, myCollider.size.y);
        myCollider.offset = new Vector2(s / 2, 0);
        myCollider.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie") && !zombies.Contains(collision.transform))
        {
            zombies.Add(collision.transform);
            UpdateMinDist();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie"))
        {
            zombies.Remove(collision.transform);
            UpdateMinDist();
        }
    }

    void Update()
    {
        // ʵʱ����������루��ʬ�ƶ�ʱ��
        if (zombies.Count > 0)
        {
            UpdateMinDist();
        }
        else
        {
            _minDist = float.MaxValue;
            _nearestZombie = null;
        }

        // ���������ٵĽ�ʬ����
        zombies.RemoveAll(t => t == null);
    }

    // ���������ʬ�� x ��ֵ�� Transform��ֻ�����Ҳཀྵʬ��
    private void UpdateMinDist()
    {
        if (myPlant == null || zombies.Count == 0)
        {
            _minDist = float.MaxValue;
            _nearestZombie = null;
            return;
        }

        _minDist = float.MaxValue;
        _nearestZombie = null;
        Vector3 plantPos = myPlant.transform.position;

        foreach (Transform zombie in zombies)
        {
            if (zombie == null) continue;
            float dist = zombie.position.x - plantPos.x;
            if (dist > 0 && dist < _minDist)
            {
                _minDist = dist;
                _nearestZombie = zombie;
            }
        }
    }
}