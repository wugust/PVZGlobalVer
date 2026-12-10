// TileCell.cs
using UnityEngine;

public class SandCell : MonoBehaviour
{
    public int sandStage = 0; // 0-4
    public Sprite[] sandSprites; // 对应不同阶段的贴图
    public SpriteRenderer groundRenderer;
    public Plant currentPlant;

    public void IncreaseSandStage()
    {
        // 若种了防风树，阻止沙化推进
        if (currentPlant != null && currentPlant.CompareTag("Forest")) return;

        if (sandStage < 4)
        {
            sandStage++;
            UpdateVisuals();
        }
    }

    public void DecreaseSandStage()
    {
        if (sandStage > 0)
        {
            sandStage--;
            UpdateVisuals();
        }
    }

    public bool CanPlant(string plantTag)
    {
        if (currentPlant != null) return false;
        // 第4阶段只能种防风树
        if (sandStage == 4 && plantTag != "Forest") return false;
        return true;
    }

    void UpdateVisuals()
    {
        groundRenderer.sprite = sandSprites[sandStage];
        // 可在此添加触发的沙化效果变化
    }
}
