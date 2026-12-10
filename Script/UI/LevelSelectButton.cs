using UnityEngine;

/// <summary>
/// 关卡按钮组件：挂载在每个选关按钮上。
///
/// 使用方式：
/// 1. 在 Inspector 里填好该按钮对应的两个参数：
///       - modeId   = 模式 id（对应 Excel 表头 id：1=冒险模式 2=挑战模式）
///       - levelId  = 关卡 id（对应 Excel 表头 levelId：1=第一关 2=第二关……）
/// 2. 把按钮的 Button.OnClick 绑定本组件的 OnClick()（无参数方法，Inspector 中必定可选），
///    选中后会调用选关Bg上的 LevelSelect.LoadLevel(modeId, levelId)。
///
/// 例：冒险模式第2关 => modeId=1, levelId=2；挑战模式第1关 => modeId=2, levelId=1
/// </summary>
public class LevelSelectButton : MonoBehaviour
{
    [Header("该按钮对应的关卡参数")]
    public int modeId = 1;    // 1=冒险模式 2=挑战模式
    public int levelId = 1;   // 1=第一关 2=第二关……

    [Tooltip("选关Bg上的 LevelSelect 脚本（不填则自动查找）")]
    public LevelSelect levelSelect;

    /// <summary>按钮 OnClick 绑定的入口（无参数，Inspector 必定可选）</summary>
    public void OnClick()
    {
        if (levelSelect == null)
        {
            levelSelect = FindObjectOfType<LevelSelect>();
        }
        if (levelSelect == null)
        {
            Debug.LogError("[LevelSelectButton] 场景中没有 LevelSelect 脚本！请挂载在选关Bg上并填写 gameSceneName");
            return;
        }

        levelSelect.LoadLevel(modeId, levelId);
    }
}
