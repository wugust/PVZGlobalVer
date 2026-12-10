using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SunManager : MonoBehaviour
{
   public static SunManager Instane {  get; private set; }

    [SerializeField]
    private int sunPoint;
    public int SunPoint
    {
        get { return sunPoint; }
       
    }
    public TextMeshProUGUI sunPointText;
    private Vector3 sunPointTextPosition;
    public float produceTime;
    private float produceTimer;
    public GameObject sunPrefab;
    public bool isStartProduce;

    private void Awake()
    {
        Instane = this;
    }
    private void Start()
    {
        isStartProduce = false; // 阳光自动生成由 GameReallyStart 开启，选卡阶段不产阳光
        UpdateSunPointText();
        CalcSunPointTextPosition();
    }
    private void Update()
    {
        if (isStartProduce)
        {

            ProduceSun();
        }
    }
    public void StartProduce()
    {
        isStartProduce = true;
    }
    public void StopProduce()
    {
        isStartProduce = false;
    }

    private void UpdateSunPointText()
    {
        sunPointText.text = sunPoint.ToString();
    }

    public void SubSun(int point)
    {
        sunPoint -= point;
        UpdateSunPointText();
    }
    public void AddSun(int point)
    {
        sunPoint += point;
        UpdateSunPointText();
        Debug.Log("SunPoint:" + sunPoint);
    }

    public Vector3 GetSunPointTextPosition()
    {
        return sunPointTextPosition;
    }

    private void CalcSunPointTextPosition()
    {
        Vector3 position = Camera.main.ScreenToWorldPoint(sunPointText.transform.position);
        position.z = 0;
        sunPointTextPosition = position;
    }

    public void ProduceSun()
    {
        produceTimer += Time.deltaTime;
        if (produceTimer > produceTime)
        {
            produceTimer = 0;
            Vector3 position = new Vector3(Random.Range(-5f, 6f), 6.2f, -1);
            GameObject go = GameObject.Instantiate(sunPrefab,position,Quaternion.identity);

            position.y = Random.Range(-4, 3f);
            go.GetComponent<SunAnim>().LinearTo(position);
        }
    }

}











