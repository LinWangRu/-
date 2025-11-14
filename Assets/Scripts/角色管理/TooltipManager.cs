using UnityEngine;
using TMPro;
using System.Text;
using System.Collections.Generic;
using Unity.VisualScripting;

/// <summary>
/// (最终版) 匹配 TipPanel 的结构。
/// 使用数组来匹配 ShuZhi 的网格布局。
/// </summary>
public class TooltipManager : MonoBehaviour
{
    public static TooltipManager Instance;

    [Header("UI 引用 (根据你的截图)")]
    [SerializeField]
    [Tooltip("请拖拽 'TipPanel' 物体")]
    private GameObject tipPanel; //

    [Header("Name")]
    [SerializeField]
    [Tooltip("请拖拽 'Name' -> 'CharacterName' 物体")]
    private TextMeshProUGUI characterNameText; //

    [Header("ShuZhi (数值)")]
    [SerializeField]
    [Tooltip("请将 'ShuZhi' 下的 8 个 StatusText 物体一起拖到这里")]
    private TextMeshProUGUI[] statusTexts; 


    [Header("Skills")]
    [SerializeField]
    [Tooltip("请拖拽 'Skills' -> 'Text (TMP)' 物体")]
    private TextMeshProUGUI skillsText; //


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            if (tipPanel != null)
            {
                tipPanel.SetActive(false); // 确保开始时隐藏
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// (已修改) 显示提示框，通过索引填充 statusTexts 数组
    /// </summary>
    public void ShowTooltip(CharacterData data)
    {
        if (data == null) return;
        if (tipPanel == null) return;

        // 1. 填充名称
        if (characterNameText != null)
        {
            characterNameText.text = data.characterName;
        }

        // 2. (*** 核心修改 ***) 
        // 通过索引填充 statusTexts 数组。
        // (请确保你的网格布局中的物体顺序是正确的)
        if (statusTexts != null && statusTexts.Length >= 8)
        {
            // 假设顺序与你的截图视觉顺序一致
            statusTexts[0].text = $"{data.physicalAttack}";
            statusTexts[1].text = $" {data.magicalAttack}";
            statusTexts[2].text = $" {data.initialHealth}";
            statusTexts[3].text = $" {data.maxHealth}";
            statusTexts[4].text = $" {data.physicalDefense}";
            statusTexts[5].text = $" {data.magicalDefense}";
            statusTexts[6].text = $" {data.actionHealAmount}";
            statusTexts[7].text = $" {data.attackRange}";
        }

        if (skillsText != null)
        {
            StringBuilder skillsBuilder = new StringBuilder();
            foreach (SkillData skillData in data.characterSkills)
            {
                if (skillData != null)
                {
                    skillsBuilder.AppendLine($"【{skillData.skillName}】");
                    skillsBuilder.AppendLine(skillData.description);
                }
            }
            skillsText.text = skillsBuilder.ToString();
        }

        // 4. 显示面板
        tipPanel.SetActive(true);
    }

    /// <summary>
    /// 隐藏提示框
    /// </summary>
    public void HideTooltip()
    {
        if (tipPanel != null)
        {
            tipPanel.SetActive(false);
        }
    }
}
