using UnityEngine;
using TMPro;

/// <summary>
/// 浮动战斗文本的专属管理器 (单例)
/// </summary>
public class FloatingTextManager : MonoBehaviour
{
    // --- (单例模式: 允许从任何地方访问) ---
    public static FloatingTextManager Instance { get; private set; }

    void Awake()
    {
        // (设置单例)
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }
    // --- (单例结束) ---

    [Header("浮动战斗文本 (FCT)")]
    [SerializeField]
    [Tooltip("请拖拽 'FloatingText_Prefab' 预制体")]
    private GameObject floatingTextPrefab;

    [SerializeField]
    [Tooltip("请拖拽你的主 UI 画布 (Canvas) 的 Transform")]
    private Transform mainCanvasTransform;

    [SerializeField]
    [Tooltip("文本在角色头顶上方生成的像素高度")]
    private float textSpawnOffsetY = 50f;

    [Header("FCT 颜色")]
    [SerializeField] private Color physicalDamageColor = Color.red;
    [SerializeField] private Color magicalDamageColor = new Color(0.8f, 0.4f, 1f); // 紫色
    [SerializeField] private Color trueDamageColor = Color.white;
    [SerializeField] private Color healColor = new Color(0.1f, 0.8f, 0.2f); // 深绿色

    public enum FloatingTextType { Physical, Magical, True, Heal }


    /// <summary>
    /// (公共方法) 在指定角色身上生成一个浮动战斗文本
    /// </summary>
    public void ShowFloatingText(PlayerCharacter target, int amount, FloatingTextType type)
    {
        if (floatingTextPrefab == null || mainCanvasTransform == null || target == null || amount == 0)
        {
            return;
        }

        // 1. --- 确定文本和颜色 ---
        string textToShow = "";
        Color textColor = Color.black;

        switch (type)
        {
            case FloatingTextType.Physical:
                textToShow = $"-{amount}";
                textColor = physicalDamageColor;
                break;
            case FloatingTextType.Magical:
                textToShow = $"-{amount}";
                textColor = magicalDamageColor;
                break;
            case FloatingTextType.True:
                textToShow = $"-{amount}";
                textColor = trueDamageColor;
                break;
            case FloatingTextType.Heal:
                textToShow = $"+{amount}";
                textColor = healColor;
                break;
        }

        // 2. --- 确定屏幕位置 ---
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("[ShowFloatingText] 找不到主摄像机 (Main Camera)!");
            return;
        }

        // (核心：将 3D 世界坐标 转换为 2D 屏幕坐标)
        Vector3 screenPosition = mainCamera.WorldToScreenPoint(target.transform.position);
        screenPosition.y += textSpawnOffsetY;

        // 3. --- 实例化并初始化 ---
        GameObject textInstance = Instantiate(floatingTextPrefab, screenPosition, Quaternion.identity, mainCanvasTransform);

        FloatingCombatText fct = textInstance.GetComponent<FloatingCombatText>();
        if (fct != null)
        {
            fct.Initialize(textToShow, textColor, screenPosition);
        }
        else
        {
            Debug.LogError($"[ShowFloatingText] 预制体 {floatingTextPrefab.name} 上没有找到 FloatingCombatText.cs 脚本!");
            Destroy(textInstance);
        }
    }
}
