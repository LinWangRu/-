using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// 挂载在“浮动伤害/治疗”预制体上，控制其动画和生命周期。
/// </summary>
[RequireComponent(typeof(TextMeshProUGUI))]
public class FloatingCombatText : MonoBehaviour
{
    [Header("动画设置")]
    [SerializeField]
    [Tooltip("在屏幕上向上移动的总像素距离")]
    private float moveDistance = 150f;

    [SerializeField]
    [Tooltip("文本在屏幕上停留的总时间（秒）")]
    private float lifetime = 2.0f;

    [SerializeField]
    [Tooltip("在N秒后开始淡出 (应小于 Lifetime)")]
    private float fadeStartTime = 0.5f;


    // 内部引用
    private TextMeshProUGUI textMesh;
    private RectTransform rectTransform;
    private float timer = 0f;

    // 动画起始/结束状态
    private Vector3 startPosition;
    private Color startColor;

    // (在 Awake 中获取引用)
    void Awake()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
        rectTransform = GetComponent<RectTransform>();
    }

    /// <summary>
    /// (由 FloatingTextManager 调用) 初始化并启动动画
    /// </summary>
    public void Initialize(string text, Color color, Vector3 screenPosition)
    {
        // 1. 设置文本和颜色
        textMesh.text = text;
        textMesh.color = color;

        // 2. 记录起始状态
        startColor = color;
        rectTransform.position = screenPosition;
        startPosition = screenPosition;

        // 3. 重置计时器并激活
        timer = 0f;
        gameObject.SetActive(true);

        // 4. 在生命周期结束后自动销毁
        // (注意: 如果你要使用对象池，请修改这里)
        Destroy(gameObject, lifetime);
    }

    // (每帧更新动画)
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > lifetime)
        {
            // (理论上已被 Destroy，以防万一)
            return;
        }

        // --- 1. 计算归一化时间 (t 从 0.0 变为 1.0) ---
        float t = timer / lifetime;

        // --- 2. 动画：位置 (匀速向上) ---
        // (Lerp: 在 start 和 end 之间根据 t 插值)
        Vector3 targetPosition = startPosition + new Vector3(0, moveDistance, 0);
        rectTransform.position = Vector3.Lerp(startPosition, targetPosition, t);

        // --- 3. 动画：淡出 (在 fadeStartTime 之后) ---
        if (timer > fadeStartTime)
        {
            // (t_fade: 在淡出阶段从 0.0 变为 1.0)
            float t_fade = (timer - fadeStartTime) / (lifetime - fadeStartTime);

            // (alpha: 从 1.0 变为 0.0)
            float alpha = Mathf.Lerp(1.0f, 0.0f, t_fade);

            // (设置文本颜色)
            textMesh.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
        }
    }
}