using UnityEngine;
using UnityEngine.UI;              // (必须) 导入UI库
using UnityEngine.SceneManagement; // (必须) 导入场景管理库
using TMPro;                       // (新增) 导入 TextMeshPro 库
using System.Collections.Generic;    // (新增) 导入列表库
using System.Linq;                 // (新增) 导入 Linq 库

/// <summary>
/// 管理主菜单场景的按钮逻辑。
/// (已修改：增加了设置面板、分辨率和全屏功能)
/// </summary>
public class MenuManager : MonoBehaviour
{
    [Header("面板引用 (Panels)")]
    [SerializeField]
    [Tooltip("包含“开始”、“退出”、“设置”按钮的面板")]
    private GameObject menuButtonsPanel; // (*** 1. 新增: 引用你的 'MenuButtons' ***)

    [SerializeField]
    [Tooltip("包含分辨率和返回按钮的面板")]
    private GameObject settingsPanel;    // (*** 2. 新增: 引用你刚创建的 'SettingsPanel' ***)

    [Header("主菜单按钮")]
    [SerializeField]
    private Button startButton;

    [SerializeField]
    private Button exitButton;

    [SerializeField]
    [Tooltip("请从 Hierarchy 拖拽 'Setting' 按钮 到这里")]
    private Button settingsButton; // (*** 3. 新增: 引用 'Setting' 按钮 ***)

    [Header("设置界面按钮和UI")]
    [SerializeField]
    [Tooltip("请从 'SettingsPanel' 拖拽 'BackButton' 到这里")]
    private Button backButton; // (*** 4. 新增: 引用 'Back' 按钮 ***)

    [SerializeField]
    [Tooltip("请从 'SettingsPanel' 拖拽 'ResolutionDropdown' 到这里")]
    private TMP_Dropdown resolutionDropdown; // (*** 5. 新增: 引用分辨率下拉菜单 ***)

    [SerializeField]
    [Tooltip("请从 'SettingsPanel' 拖拽 'FullscreenToggle' 到这里")]
    private Toggle fullscreenToggle; // (*** 6. 新增: 引用全屏复选框 ***)

    [Header("场景设置")]
    [SerializeField]
    private string characterSelectSceneName = "CharacterSelectionScene";

    // (内部变量，用于存储检测到的分辨率)
    private List<Resolution> filteredResolutions;

    void Start()
    {
        // --- 1. 链接原始按钮 ---
        if (startButton != null)
        {
            startButton.onClick.AddListener(StartGame);
        }
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(ExitGame);
        }

        // --- 2. (*** 新增 ***) 链接设置按钮 ---
        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(OnSettingsClicked);
        }
        if (backButton != null)
        {
            backButton.onClick.AddListener(OnBackClicked);
        }

        // --- 3. (*** 新增 ***) 链接设置UI的 "On Value Changed" 事件 ---
        // (当用户更改选项时，自动调用 ApplyAndSaveSettings)
        if (resolutionDropdown != null)
        {
            resolutionDropdown.onValueChanged.AddListener(OnSettingsChanged);
        }
        if (fullscreenToggle != null)
        {
            fullscreenToggle.onValueChanged.AddListener(OnSettingsChanged);
        }

        // --- 4. (*** 新增 ***) 初始化设置界面 ---
        if (menuButtonsPanel != null) menuButtonsPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        PopulateResolutionDropdown();
        LoadSettings();
    }

    // --- 原始方法 (保持不变) ---
    private void StartGame()
    {
        Debug.Log($"正在加载场景: {characterSelectSceneName}");
        SceneManager.LoadScene(characterSelectSceneName);
    }

    private void ExitGame()
    {
        Debug.Log("正在退出游戏...");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // --- (*** ↓↓↓ 以下是所有新增的方法 ↓↓↓ ***) ---

    /// <summary>
    /// 当点击“设置”按钮时调用
    /// </summary>
    private void OnSettingsClicked()
    {
        if (menuButtonsPanel != null) menuButtonsPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    /// <summary>
    /// 当点击“返回”按钮时调用
    /// </summary>
    private void OnBackClicked()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (menuButtonsPanel != null) menuButtonsPanel.SetActive(true);
    }

    /// <summary>
    /// (这是 AddListener 需要的中间方法)
    /// </summary>
    private void OnSettingsChanged(int ignored)
    {
        ApplyAndSaveSettings();
    }
    private void OnSettingsChanged(bool ignored)
    {
        ApplyAndSaveSettings();
    }

    /// <summary>
    /// 填充分辨率下拉菜单
    /// </summary>
    private void PopulateResolutionDropdown()
    {
        if (resolutionDropdown == null) return;

        Resolution[] resolutions = Screen.resolutions;
        filteredResolutions = new List<Resolution>();
        List<string> options = new List<string>();

        // 过滤掉低刷新率的重复项
        HashSet<string> uniqueResolutions = new HashSet<string>();

        // 从高到低遍历
        for (int i = resolutions.Length - 1; i >= 0; i--)
        {
            Resolution res = resolutions[i];
            string resString = $"{res.width} x {res.height}";

            if (!uniqueResolutions.Contains(resString))
            {
                uniqueResolutions.Add(resString);
                filteredResolutions.Insert(0, res); // 插入到列表开头
                options.Insert(0, resString); // 插入到选项开头
            }
        }

        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
    }

    /// <summary>
    /// 加载已保存的 PlayerPrefs
    /// </summary>
    private void LoadSettings()
    {
        if (resolutionDropdown == null || fullscreenToggle == null) return;

        // 查找当前分辨率的索引
        string currentResString = $"{Screen.width} x {Screen.height}";
        int currentResIndex = filteredResolutions.FindIndex(res => $"{res.width} x {res.height}" == currentResString);
        if (currentResIndex == -1) currentResIndex = filteredResolutions.Count - 1;

        // 加载已保存的索引 (如果不存在, 则使用当前索引)
        int savedResIndex = PlayerPrefs.GetInt("ResolutionIndex", currentResIndex);
        // 加载已保存的全屏状态 (如果不存在, 则使用当前状态)
        bool isFullscreen = PlayerPrefs.GetInt("IsFullscreen", Screen.fullScreen ? 1 : 0) == 1;

        // 将加载的值应用到UI，但不触发 "onValueChanged"
        resolutionDropdown.SetValueWithoutNotify(savedResIndex);
        fullscreenToggle.SetIsOnWithoutNotify(isFullscreen);

        // (可选) 确保游戏启动时应用了保存的设置
        // ApplyAndSaveSettings();
    }

    /// <summary>
    /// 应用当前UI上的设置
    /// </summary>
    private void ApplyAndSaveSettings()
    {
        if (resolutionDropdown == null || fullscreenToggle == null) return;

        // 1. 获取选择
        Resolution selectedRes = filteredResolutions[resolutionDropdown.value];
        bool isFullscreen = fullscreenToggle.isOn;

        // 2. 应用设置
        Screen.SetResolution(selectedRes.width, selectedRes.height, isFullscreen);
        Debug.Log($"设置已应用: {selectedRes.width}x{selectedRes.height}, 全屏: {isFullscreen}");

        // 3. 保存设置
        PlayerPrefs.SetInt("ResolutionIndex", resolutionDropdown.value);
        PlayerPrefs.SetInt("IsFullscreen", isFullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    // --- (*** 新增 ***) 修改 OnDestroy ---
    private void OnDestroy()
    {
        // 移除原始监听器
        if (startButton != null)
        {
            startButton.onClick.RemoveListener(StartGame);
        }
        if (exitButton != null)
        {
            exitButton.onClick.RemoveListener(ExitGame);
        }

        // 移除新监听器
        if (settingsButton != null)
        {
            settingsButton.onClick.RemoveListener(OnSettingsClicked);
        }
        if (backButton != null)
        {
            backButton.onClick.RemoveListener(OnBackClicked);
        }
        if (resolutionDropdown != null)
        {
            resolutionDropdown.onValueChanged.RemoveListener(OnSettingsChanged);
        }
        if (fullscreenToggle != null)
        {
            fullscreenToggle.onValueChanged.RemoveListener(OnSettingsChanged);
        }
    }
}