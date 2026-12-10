using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NewCard : MonoBehaviour
{
    public GameObject darkBg;
    public GameObject progressCard;
    public float cdTime;
    public int needSunPoint;
    public float cdTimer;
    void Start()
    {
        darkBg = transform.Find("black").gameObject;
        progressCard = transform.Find("progress").gameObject;
        
    }
    void Update()
    {
        cdTimer += Time.deltaTime;
        UpdateProgress();
        CheckDarkBg();
    }
    void UpdateProgress()
    {
        float per = Mathf.Clamp(cdTimer / cdTime, 0, 1);
        progressCard.GetComponent<Image>().fillAmount = 1 - per;
    }
    void CheckDarkBg()
    {
        if (progressCard.GetComponent<Image>().fillAmount == 0 && SunManager.Instane.SunPoint >= needSunPoint)
        {
            darkBg.SetActive(false);
            
        }
        else
        {
            darkBg.SetActive(true);
        }
    }
}
