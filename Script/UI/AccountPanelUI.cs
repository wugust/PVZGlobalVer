using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 账户管理弹窗：新建账户 + 已有账户列表（点选即切换）+ 删除当前账户。
///
/// 使用方式（场景搭建）：
///   1. 建一个面板物体（默认隐藏）挂本脚本；
///   2. 输入框：TMP 版（Input Field - TextMeshPro）拖到 tmpInputField，
///      或旧版（Input Field / Legacy）拖到 legacyInputField；两个都不拖会在面板内自动查找；
///   3. content：已有账户列表的父物体，建议挂 VerticalLayoutGroup（子项由代码动态生成）；
///   4. 按钮 OnClick 绑定：新建按钮 -> OnCreateButtonClick()；删除按钮 -> OnDeleteButtonClick()；
///      关闭按钮 -> Hide()。
/// </summary>
public class AccountPanelUI : MonoBehaviour
{
    [Header("新建账户输入框（TMP 版，二选一）")]
    public TMP_InputField tmpInputField;

    [Header("新建账户输入框（旧版 Input Field，二选一）")]
    public InputField legacyInputField;

    [Header("已有账户列表的父物体（建议挂 VerticalLayoutGroup）")]
    public Transform content;

    [Header("行按钮外观（不拖则用默认按钮外观，建议拖场景里已有的 Button/Image 样式）")]
    public Button rowButtonTemplate;

    private readonly List<GameObject> rowObjects = new List<GameObject>();

    private void Start()
    {
        // 两个输入框都没拖时，在面板子物体里自动找（TMP 优先）
        if (tmpInputField == null && legacyInputField == null)
        {
            tmpInputField = GetComponentInChildren<TMP_InputField>(true);
            if (tmpInputField == null)
                legacyInputField = GetComponentInChildren<InputField>(true);
        }

        // 面板默认隐藏（不覆盖你在场景里设好的初始状态）
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.OnUserChanged += RefreshList;
        }
        RefreshList();
    }

    private void OnDestroy()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.OnUserChanged -= RefreshList;
        }
    }

    /// <summary>打开面板并刷新</summary>
    public void Show()
    {
        gameObject.SetActive(true);
        RefreshList();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    // 读取/清空输入框（兼容两种输入框）
    private string ReadInputText()
    {
        if (tmpInputField != null) return tmpInputField.text;
        if (legacyInputField != null) return legacyInputField.text;
        return null;
    }

    private void ClearInputText()
    {
        if (tmpInputField != null) tmpInputField.text = "";
        if (legacyInputField != null) legacyInputField.text = "";
    }

    // ---- 按钮回调 ----

    /// <summary>新建账户按钮</summary>
    public void OnCreateButtonClick()
    {
        string name = ReadInputText();
        if (name == null)
        {
            Debug.LogWarning("[AccountPanelUI] 未绑定输入框（tmpInputField / legacyInputField），无法新建账户");
            return;
        }

        if (SaveManager.Instance != null && SaveManager.Instance.CreateUser(name))
        {
            ClearInputText();
            Debug.Log($"[AccountPanelUI] 已创建并切换账户：{name}");
        }
        else
        {
            Debug.LogWarning($"[AccountPanelUI] 创建账户失败（空名或重名）：{name}");
        }
        RefreshList();
    }

    /// <summary>删除当前账户按钮</summary>
    public void OnDeleteButtonClick()
    {
        SaveManager sm = SaveManager.Instance;
        if (sm == null || !sm.HasUser) return;

        string name = sm.CurrentUserName;
        sm.DeleteUser(name);
        Debug.Log($"[AccountPanelUI] 已删除账户：{name}");
        RefreshList();
    }

    /// <summary>重绘账户列表</summary>
    public void RefreshList()
    {
        // 清理旧行
        foreach (GameObject go in rowObjects)
        {
            if (go != null) Destroy(go);
        }
        rowObjects.Clear();

        if (content == null) return;
        SaveManager sm = SaveManager.Instance;
        if (sm == null) return;

        List<string> users = sm.GetAllUsers();
        string currentName = sm.CurrentUserName;

        // 当前用户放最上面，其余按创建顺序
        users.Sort((a, b) =>
        {
            bool ca = a == currentName, cb = b == currentName;
            if (ca && !cb) return -1;
            if (!ca && cb) return 1;
            return 0;
        });

        foreach (string userName in users)
        {
            GameObject row = BuildRow(userName, userName == currentName);
            if (row != null) rowObjects.Add(row);
        }
    }

    // 生成一行账户按钮（点选即切换）
    private GameObject BuildRow(string userName, bool isCurrent)
    {
        // 有模板则克隆模板
        if (rowButtonTemplate != null)
        {
            Button tplBtn = Instantiate(rowButtonTemplate, content);
            tplBtn.name = "Account_" + userName;
            tplBtn.onClick.RemoveAllListeners();
            Text txt = tplBtn.GetComponentInChildren<Text>(true);
            TextMeshProUGUI tmp = tplBtn.GetComponentInChildren<TextMeshProUGUI>(true);
            string labelText = isCurrent ? $"✔ {userName}（当前）" : userName;
            if (tmp != null) tmp.text = labelText;
            else if (txt != null) txt.text = labelText;

            tplBtn.onClick.AddListener(() =>
            {
                if (SaveManager.Instance != null) SaveManager.Instance.SwitchUser(userName);
            });
            return tplBtn.gameObject;
        }

        // 无模板：纯代码构建一个带文字的基础按钮（白底黑字，点击切换）
        GameObject go = new GameObject("Account_" + userName, typeof(RectTransform));
        go.transform.SetParent(content, false);

        RectTransform rt = (RectTransform)go.transform;
        rt.sizeDelta = new Vector2(0, 36f);
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);

        Image img = go.AddComponent<Image>();
        img.color = isCurrent ? new Color(0.75f, 0.9f, 1f, 1f) : new Color(1f, 1f, 1f, 1f);

        Button rowBtn = go.AddComponent<Button>();
        rowBtn.targetGraphic = img;
        rowBtn.transition = Selectable.Transition.ColorTint;

        GameObject labelGo = new GameObject("Label", typeof(RectTransform));
        labelGo.transform.SetParent(rt, false);
        RectTransform lrt = (RectTransform)labelGo.transform;
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.offsetMin = Vector2.zero;
        lrt.offsetMax = Vector2.zero;

        TextMeshProUGUI rowLabel = labelGo.AddComponent<TextMeshProUGUI>();
        rowLabel.text = isCurrent ? $"✔ {userName}（当前）" : userName;
        rowLabel.fontSize = 18f;
        rowLabel.color = Color.black;
        rowLabel.alignment = TextAlignmentOptions.Center;

        rowBtn.onClick.AddListener(() =>
        {
            if (SaveManager.Instance != null) SaveManager.Instance.SwitchUser(userName);
        });
        return go;
    }
}
