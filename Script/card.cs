using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

enum CardState
{
    Disabled,
    Cooling,
    WaitingSun,
    Ready
}

public class card : MonoBehaviour
{
    // 冷却 准备 种植
    private CardState cardState = CardState.Disabled;

    [Header("卡片对应的植物预制体")]
    public GameObject objectPrefab; // 这张卡片需要种植的植物预制体（如 Peashooter prefab）

    public GameObject cardLight;
    public GameObject cardGray;
    public Image cardBk;

    [SerializeField]
    public float cdTime = 2;
    public float cdTimer = 0;

    [SerializeField]
    public int needSunPoint = 50;

    [Header("紫卡相关")]
    public bool isPurpleCard = false;
    public GameObject purpleTargetPrefab; // 紫卡目标植物预制体（如 Peashooter prefab）

    public void Update()
    {
        switch (cardState)
        {
            case CardState.Cooling:
                CoolingUpdate();
                break;
            case CardState.WaitingSun:
                WaitingSunUpdate();
                break;
            case CardState.Ready:
                ReadyUpdate();
                break;
            default:
                break;
        }
    }

    public void DisableCard()
    {
        cardState = CardState.Disabled;
    }
    public void EnableCard()
    {
        TransitionToCooling();
    }
    public void ReadyCard()
    {
        TransitionToReady();
    }
    void CoolingUpdate()
    {
        cdTimer += Time.deltaTime;

        cardBk.fillAmount = (cdTime - cdTimer) / cdTime;

        if (cdTimer >= cdTime)
        {
            TransitionToWaitingSun();
        }

    }
    void WaitingSunUpdate()
    {
        if (needSunPoint <= SunManager.Instane.SunPoint)
        {
            TransitionToReady();
        }
    }
    void ReadyUpdate()
    {
        if (needSunPoint > SunManager.Instane.SunPoint)
        {
            TransitionToWaitingSun();
        }
    }

    void TransitionToWaitingSun()
    {
        cardState = CardState.WaitingSun;

        cardLight.SetActive(true);
        cardGray.SetActive(true);
        cardBk.gameObject.SetActive(false);
    }

    void TransitionToReady()
    {
        cardState = CardState.Ready;

        cardLight.SetActive(true);
        cardGray.SetActive(false);
        cardBk.gameObject.SetActive(false);

    }
    void TransitionToCooling()
    {
        cardState = CardState.Cooling;
        cdTimer = 0;
        cardLight.SetActive(true);
        cardGray.SetActive(true);
        cardBk.gameObject.SetActive(true);
    }
    public void OnClick()
    {
        AudioManager.Instance.PlayClip(Config.seed);
        if (cardState == CardState.Disabled) return;
        if (needSunPoint > SunManager.Instane.SunPoint) return;

        bool isSuccess;
        if (isPurpleCard)//选择紫卡逻辑
            isSuccess = HandManager.Instance.AddPurplePlant(this);
        else
            isSuccess = HandManager.Instance.AddPlant(this);

        if (isSuccess)
        {
            SunManager.Instane.SubSun(needSunPoint);
            TransitionToCooling();
        }
    }

    public void Refund()
    {
        // 1. 退还扣除的阳光
        SunManager.Instane.AddSun(needSunPoint);

        // 2. 取消冷却状态，恢复为可种植状态（因为取消种植，防止再次点击时无法种植）
        cdTimer = cdTime; // 设置冷却时间
        TransitionToReady();
    }


}
