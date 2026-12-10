using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ============================================================
// 选卡面板（卡池界面）：对应参考脚本 AllCardPanelRC
// 1. Start 时生成 40 个占位格（Card0~Card39），并默认隐藏面板
// 2. GameManager 在准备阶段结束后调用 InitCards()，把卡池中的卡片填进格子
// 3. 点击池中卡片 -> 选中 -> 飞入下方选卡列表（CardListUI）
// 4. 点"开始"按钮 -> OnBtnStart -> GameManager.GameReallyStart()
// ============================================================
public class ChooseCardPenel : MonoBehaviour
{
    public GameObject Bg;
    public GameObject beforeCardPrefab;   // 占位格预制件
    public CardListUI cardListUI;         // 选卡列表（下方已选卡片栏）

    public const int MaxSlots = 40;

    void Start()
    {
        // 生成 40 个占位格
        for (int i = 0; i < MaxSlots; i++)
        {
            GameObject beforeCard = Instantiate(beforeCardPrefab, Bg.transform);
            beforeCard.name = "Card" + i.ToString();
        }

        // 选卡面板默认隐藏，由 GameManager 在选卡阶段打开
        gameObject.SetActive(false);
    }

    // 把卡池（GameManager.plantInfo）中的卡片填进对应格子（只放当前存档已解锁的植物）
    public void InitCards()
    {
        if (GameManager.Instance == null || GameManager.Instance.plantInfo == null)
        {
            Debug.LogWarning("[ChooseCardPenel] 未找到植物卡池（GameManager.plantInfo）！");
            return;
        }

        SaveManager sm = SaveManager.Instance;
        int shown = 0, locked = 0;

        foreach (PlantInfoEntry entry in GameManager.Instance.plantInfo.plantInfoList)
        {
            if (entry == null || entry.cardPrefab == null) continue;

            // 存档过滤：未解锁的植物不放入卡池格子
            if (sm != null && !sm.IsPlantUnlocked(entry.plantId))
            {
                locked++;
                continue;
            }

            Transform cardParent = Bg.transform.Find("Card" + entry.plantId);
            if (cardParent == null)
            {
                Debug.LogWarning($"[ChooseCardPenel] 卡池格子 Card{entry.plantId} 不存在（plantId 需在 0~{MaxSlots - 1} 内）");
                continue;
            }

            GameObject reallyCard = Instantiate(entry.cardPrefab, cardParent);
            reallyCard.transform.localPosition = Vector2.zero;
            reallyCard.name = "BeforeCard";

            ClickPlantCard clickCard = reallyCard.GetComponent<ClickPlantCard>();
            if (clickCard != null)
            {
                clickCard.plantInfo = entry;
                clickCard.originSlot = cardParent; // 记住原位，取消选择时返回
                clickCard.selectMode = true;
                clickCard.onSelected = OnSelectCard;
            }
            shown++;
        }

        Debug.Log($"[ChooseCardPenel] 选卡面板就绪：可用 {shown} 株，未解锁 {locked} 株（当前用户：{SaveManager.Instance.CurrentUserName}）");
    }

    // 点击池中卡片：未选中则加入选卡列表，已选中（在列表中）则返回原位置
    public void OnSelectCard(ClickPlantCard card)
    {
        if (card == null || cardListUI == null) return;

        if (cardListUI.selectedCards.Contains(card.gameObject))
        {
            // 已选中：再点一次 -> 取消选择，返回选卡面板原位置
            cardListUI.RemoveSelectedCard(card.gameObject);
            if (card.originSlot != null)
            {
                card.transform.SetParent(card.originSlot, false);
                card.transform.localPosition = Vector2.zero;
                card.transform.localScale = Vector3.one;
            }
        }
        else
        {
            // 未选中：加入选卡列表（GridLayoutGroup 自动排列）
            if (!cardListUI.AddSelectedCard(card.gameObject))
            {
                Debug.LogWarning("[ChooseCardPenel] 选卡已满，无法继续选择！");
            }
        }
    }

    // "开始"按钮回调
    public void OnBtnStart()
    {
        GameManager.Instance.GameReallyStart();
    }
}
