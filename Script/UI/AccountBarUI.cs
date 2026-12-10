using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 主页面顶部的用户信息条：显示当前用户名 + 「切换用户」入口。
///
/// 使用方式（场景搭建）：
///   1. 在主页 Canvas 下创建一个物体（如 AccountBar）挂本脚本；
///   2. 给脚本的 nameText 字段拖一个 TMP_Text（子物体也行，不拖自动查找第一个 TMP_Text）；
///   3. 放一个"切换"按钮，把按钮 OnClick 绑定到本脚本的 OnSwitchButtonClick()。
/// </summary>
public class AccountBarUI : MonoBehaviour
{
    [Header("显示用户名的文本（不拖则自动查找子物体第一个 TMP_Text）")]
    public TMP_Text nameText;

    [Header("账户管理面板（点「切换用户」时打开），不拖则自动 Find 场景中的 AccountPanelUI")]
    public AccountPanelUI panel;

    private void Start()
    {
        if (nameText == null) nameText = GetComponentInChildren<TMP_Text>(true);
        if (panel == null) panel = FindObjectOfType<AccountPanelUI>(true);

        // 订阅用户变更：切换账户后立刻刷新显示
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.OnUserChanged += Refresh;
        }
        Refresh();
    }

    private void OnDestroy()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.OnUserChanged -= Refresh;
        }
    }

    /// <summary>刷新文本：当前用户名 + 冒险进度</summary>
    public void Refresh()
    {
        if (nameText == null) return;
        SaveManager sm = SaveManager.Instance;
        if (sm == null || !sm.HasUser)
        {
            nameText.text = "未登录";
            return;
        }
        nameText.text = $"{sm.CurrentUserName}  ·  冒险 {sm.AdventureMaxLevel} 关";
    }

    /// <summary>按钮回调：打开账户管理面板</summary>
    public void OnSwitchButtonClick()
    {
        if (panel == null) panel = FindObjectOfType<AccountPanelUI>(true);
        if (panel != null)
        {
            panel.Show();
        }
        else
        {
            Debug.LogWarning("[AccountBarUI] 场景中没有 AccountPanelUI，请先搭好账户面板并绑定");
        }
    }
}
