using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

// ============================================================
// 选卡列表（下方已选卡片栏）
// 1. 选卡阶段：AddSelectedCard 把选中的卡片挂到 CardListBg 下，
//    由 CardListBg 上的 GridLayoutGroup 自动排列（间距/尺寸等由引擎侧配置）
// 2. 游戏开始：ShowCardList 滑出卡片栏并启用已选卡片（ClickPlantCard）
// ============================================================
public class CardListUI : MonoBehaviour
{
    [Header("GridLayoutGroup 所在物体（默认自动查找子物体 CardListBg）")]
    public Transform cardListBg;

    public List<GameObject> selectedCards = new List<GameObject>(); // 已选卡片
    public int maxCards = 8;                                        // 最多可选卡片数

    private void Awake()
    {
        if (cardListBg == null)
        {
            Transform bg = transform.Find("CardListBg");
            if (bg != null) cardListBg = bg;
        }
    }

    // 选卡阶段：加入一张已选卡片到 CardListBg 下，由 GridLayoutGroup 自动排列
    public bool AddSelectedCard(GameObject cardObj)
    {
        if (cardObj == null) return false;
        if (selectedCards.Contains(cardObj)) return false;
        if (selectedCards.Count >= maxCards) return false;

        selectedCards.Add(cardObj);

        Transform parent = cardListBg != null ? cardListBg : transform;
        cardObj.transform.SetParent(parent, false);
        cardObj.transform.localScale = Vector3.one;
        cardObj.transform.localPosition = Vector3.zero;

        return true;
    }

    // 选卡阶段：移除一张已选卡片（GridLayoutGroup 会自动重排剩余卡片，放回原位由调用方负责）
    public void RemoveSelectedCard(GameObject cardObj)
    {
        selectedCards.Remove(cardObj);
    }

    // 游戏开始：滑出卡片栏并启用已选卡片
    public void ShowCardList()
    {
        GetComponent<RectTransform>().DOLocalMoveY(458, 0.5f).OnComplete(EnableCardList);
    }

    // 隐藏/禁用卡片栏
    public void DisableCardList()
    {
        foreach (GameObject cardObj in selectedCards)
        {
            if (cardObj != null) cardObj.SetActive(false);
        }
    }

    void EnableCardList()
    {
        foreach (GameObject cardObj in selectedCards)
        {
            if (cardObj != null) cardObj.SetActive(true);
        }
    }
}
