using System.Collections.Generic;
using UnityEngine;

// ============================================================
// 植物卡池（对应参考脚本 PlantInfoRC）
// 一个 PlantInfo 资产 = 本游戏所有可用的植物卡片集合。
// 每关开始时的选卡面板（ChooseCardPenel）会按 plantId 把卡片填进对应格子。
// ============================================================
[CreateAssetMenu(menuName = "PvZ/植物卡池", fileName = "PlantInfo", order = 0)]
public class PlantInfo : ScriptableObject
{
    public List<PlantInfoEntry> plantInfoList = new List<PlantInfoEntry>();
}

[System.Serializable]
public class PlantInfoEntry
{
    public int plantId;           // 卡池格子索引（对应选卡面板 "Card{plantId}"，0~39）
    public string plantName;      // 植物名称
    public string description;    // 说明
    public GameObject cardPrefab; // 卡片预制件（挂 ClickPlantCard，配置好冷却/阳光/植物）
}
