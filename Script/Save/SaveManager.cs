using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

/// <summary>
/// 存档管理器（单例，DontDestroyOnLoad 跨场景常驻）。
///
/// 存储布局（Application.persistentDataPath/SaveData/ 下）：
///   accounts.json        —— 账户列表 + 当前登录用户名
///   {用户名}.json        —— 每个用户各自的通关进度（UserSaveData）
///
/// 设计约定：
///   - 本地免密多档：用户名即存档名；
///   - 无任何账户 / 当前账户失效时自动创建默认档 "Player"（方便直接进战斗调试）；
///   - 植物解锁由 PlantUnlockData 决定（优先 Resources/AdventureUnlocks.asset，否则内置默认）。
///
/// 挂载方式：可在主菜单等最先加载的场景放一个空物体挂本脚本；
/// 不挂也能用——Instance 首次访问时会自动创建常驻单例。
/// </summary>
public class SaveManager : MonoBehaviour
{
    public const string AccountsFile = "accounts.json";

    private static SaveManager _instance;
    public static SaveManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<SaveManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("SaveManager");
                    _instance = go.AddComponent<SaveManager>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instance;
        }
    }

    [Header("（可选）内置映射不存在时用于覆盖默认映射")]
    public PlantUnlockData unlockData;

    private PlantUnlockData _resolvedUnlockData;

    /// <summary>账户索引：账户列表 + 当前用户名</summary>
    [Serializable]
    private class AccountIndex
    {
        public string currentUserName = "";
        public List<string> userNames = new List<string>();
    }

    private AccountIndex index = new AccountIndex();
    private UserSaveData current = null;

    /// <summary>当前登录用户发生变更（切换/新建/删除/首次加载）时触发，UI 据此刷新</summary>
    public event Action OnUserChanged;

    /// <summary>存档根目录</summary>
    public static string SaveRootPath
    {
        get { return Path.Combine(Application.persistentDataPath, "SaveData"); }
    }

    // -------------------- 生命周期 --------------------

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);

        LoadAll();
    }

    private void LoadAll()
    {
        try
        {
            string dir = SaveRootPath;
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            string indexPath = Path.Combine(dir, AccountsFile);
            if (File.Exists(indexPath))
            {
                index = JsonUtility.FromJson<AccountIndex>(File.ReadAllText(indexPath)) ?? new AccountIndex();
            }
            else
            {
                index = new AccountIndex();
            }
            if (index.userNames == null) index.userNames = new List<string>();

            // 恢复当前用户
            if (!string.IsNullOrEmpty(index.currentUserName))
            {
                current = LoadUser(index.currentUserName);
            }

            // 兜底：无账户或当前档失效 -> 自动建默认档，保证任何场景都能直接游玩/调试
            if (current == null)
            {
                CreateUserInternal("Player");
                Debug.Log("[SaveManager] 未找到可用账户，已自动创建默认档：Player");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveManager] 加载存档失败：{e.Message}");
            if (current == null)
            {
                current = UserSaveData.CreateNew("Player");
                index.currentUserName = "Player";
                index.userNames = new List<string> { "Player" };
            }
        }

        SaveAccountsIndex();
        OnUserChanged?.Invoke();
    }

    // -------------------- 对外查询 --------------------

    /// <summary>当前是否已有一个有效用户（加载成功后恒为 true，因为会自动兜底）</summary>
    public bool HasUser { get { return current != null; } }

    /// <summary>当前用户名</summary>
    public string CurrentUserName { get { return current != null ? current.userName : ""; } }

    /// <summary>冒险模式已通关最高关卡（1-x），0=一关未通</summary>
    public int AdventureMaxLevel { get { return current != null ? current.adventureMaxLevel : 0; } }

    /// <summary>挑战模式已通关最高关卡（2-x），0=一关未通</summary>
    public int ChallengeMaxLevel { get { return current != null ? current.challengeMaxLevel : 0; } }

    /// <summary>所有账户名（按创建顺序）</summary>
    public List<string> GetAllUsers()
    {
        return index.userNames != null ? new List<string>(index.userNames) : new List<string>();
    }

    /// <summary>指定模式的最高通关数（modeId：1=冒险 2=挑战）</summary>
    public int GetModeMaxLevel(int modeId)
    {
        return modeId == 2 ? ChallengeMaxLevel : AdventureMaxLevel;
    }

    // -------------------- 账户操作 --------------------

    /// <summary>创建新账户（重名/空名返回 false），成功后自动切换</summary>
    public bool CreateUser(string userName)
    {
        string name = SanitizeDisplayName(userName);
        if (string.IsNullOrEmpty(name)) return false;
        if (index.userNames.Contains(name)) return false;

        CreateUserInternal(name);
        SaveAccountsIndex();
        OnUserChanged?.Invoke();
        return true;
    }

    private void CreateUserInternal(string name)
    {
        current = UserSaveData.CreateNew(name);
        index.userNames.Add(name);
        index.currentUserName = name;
        SaveCurrent();
    }

    /// <summary>切换到指定账户（不存在返回 false）</summary>
    public bool SwitchUser(string userName)
    {
        if (!index.userNames.Contains(userName)) return false;

        current = LoadUser(userName);
        if (current == null)
        {
            // 列表里有但文件缺失：重建该用户
            current = UserSaveData.CreateNew(userName);
            SaveCurrent();
        }
        index.currentUserName = userName;
        SaveAccountsIndex();
        OnUserChanged?.Invoke();
        return true;
    }

    /// <summary>删除账户（含文件）。删除的是当前用户时自动切到下一个或重建默认档</summary>
    public bool DeleteUser(string userName)
    {
        if (!index.userNames.Contains(userName)) return false;

        index.userNames.Remove(userName);
        string path = UserFilePath(userName);
        try
        {
            if (File.Exists(path)) File.Delete(path);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[SaveManager] 删除文件失败：{e.Message}");
        }

        if (current != null && current.userName == userName)
        {
            current = null;
            if (index.userNames.Count > 0)
                SwitchUser(index.userNames[0]);
            else
                CreateUserInternal("Player");
        }

        SaveAccountsIndex();
        OnUserChanged?.Invoke();
        return true;
    }

    // -------------------- 通关写入 --------------------

    /// <summary>记录一关通关。modeId：1=冒险 2=挑战</summary>
    public void RecordModeWin(int modeId, int levelId)
    {
        if (current == null) return;

        bool changed = false;
        if (modeId == 2)
        {
            if (levelId > current.challengeMaxLevel)
            {
                current.challengeMaxLevel = levelId;
                changed = true;
            }
        }
        else
        {
            if (levelId > current.adventureMaxLevel)
            {
                current.adventureMaxLevel = levelId;
                changed = true;
            }
        }

        if (changed) SaveCurrent();
    }

    // -------------------- 植物解锁 --------------------

    /// <summary>当前存档下该植物是否已解锁（初始卡 + 已通关奖励卡）</summary>
    public bool IsPlantUnlocked(int plantId)
    {
        PlantUnlockData data = GetUnlockData();
        if (data == null) return true; // 无配置表时不做限制，避免误锁

        if (data.basePlantIds != null && data.basePlantIds.Contains(plantId)) return true;

        int adv = AdventureMaxLevel;
        if (data.adventureRewards != null)
        {
            foreach (LevelUnlockItem item in data.adventureRewards)
            {
                if (item.levelId <= adv && item.plantId == plantId) return true;
            }
        }

        int chal = ChallengeMaxLevel;
        if (data.challengeRewards != null)
        {
            foreach (LevelUnlockItem item in data.challengeRewards)
            {
                if (item.levelId <= chal && item.plantId == plantId) return true;
            }
        }

        return false;
    }

    /// <summary>关卡是否已解锁（可进入）：冒险 levelId &lt;= adventureMaxLevel+1，挑战同理</summary>
    public bool IsLevelUnlocked(int modeId, int levelId)
    {
        int max = GetModeMaxLevel(modeId);
        return levelId <= max + 1;
    }

    private PlantUnlockData GetUnlockData()
    {
        if (_resolvedUnlockData != null) return _resolvedUnlockData;

        if (unlockData != null)
        {
            _resolvedUnlockData = unlockData;
        }
        else
        {
            PlantUnlockData loaded = Resources.Load<PlantUnlockData>("AdventureUnlocks");
            _resolvedUnlockData = loaded != null ? loaded : PlantUnlockData.CreateDefault();
        }
        return _resolvedUnlockData;
    }

    // -------------------- IO 实现 --------------------

    private UserSaveData LoadUser(string userName)
    {
        string path = UserFilePath(userName);
        if (!File.Exists(path)) return null;
        try
        {
            UserSaveData data = JsonUtility.FromJson<UserSaveData>(File.ReadAllText(path));
            if (data != null) data.userName = userName; // 以文件名为准
            return data;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[SaveManager] 读取用户 {userName} 失败：{e.Message}");
            return null;
        }
    }

    private void SaveCurrent()
    {
        if (current == null) return;
        try
        {
            string dir = SaveRootPath;
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(UserFilePath(current.userName), JsonUtility.ToJson(current, true));
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveManager] 保存用户 {current.userName} 失败：{e.Message}");
        }
    }

    private void SaveAccountsIndex()
    {
        try
        {
            string dir = SaveRootPath;
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, AccountsFile), JsonUtility.ToJson(index, true));
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveManager] 保存账户索引失败：{e.Message}");
        }
    }

    private static string UserFilePath(string userName)
    {
        return Path.Combine(SaveRootPath, SanitizeFileName(userName) + ".json");
    }

    /// <summary>过滤用户名中不能用于文件名的字符，其余原样保留</summary>
    public static string SanitizeFileName(string userName)
    {
        if (string.IsNullOrEmpty(userName)) return "Player";
        char[] invalid = Path.GetInvalidFileNameChars();
        string safe = new string(userName.Select(c => invalid.Contains(c) ? '_' : c).ToArray());
        return safe.Trim();
    }

    private static string SanitizeDisplayName(string userName)
    {
        if (string.IsNullOrEmpty(userName)) return "";
        string t = userName.Trim();
        return t.Length > 0 ? t : "";
    }
}
