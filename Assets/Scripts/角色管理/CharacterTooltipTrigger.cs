using UnityEngine;
using UnityEngine.EventSystems; // 导入事件系统
using UnityEngine.UI;         
/// <summary>
/// 负责监听鼠标的进入和离开事件。
/// (新增功能: 如果按钮可交互，则不显示提示)
/// </summary>
public class CharacterTooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // 这个索引将由 BattleManager 或 ActionManager 自动设置
    public int playerIndex;

    private BattleManager battleManager;
    private TooltipManager tooltipManager;

    // 用于引用此 GameObject 上的 Button 组件
    private Button myButton;

    void Start()
    {
        battleManager = FindObjectOfType<BattleManager>();
        tooltipManager = TooltipManager.Instance;

        myButton = GetComponent<Button>();
    }

    // 当鼠标进入这个UI元素的范围时调用
    public void OnPointerEnter(PointerEventData eventData)
    {

        // 检查：如果我们找到了一个 Button (myButton != null)
        // 并且这个 Button 当前是可交互的 (myButton.interactable == true)
        // 那么就立即停止，不显示提示框。
        if (myButton != null && myButton.interactable)
        {
            return; // 正在选择目标，禁止弹出
        }

        // --- 只有在按钮不可交互时，才执行以下逻辑 ---

        if (battleManager == null || tooltipManager == null) return;
        if (playerIndex < 0 || playerIndex >= battleManager.players.Length) return;

        // 1. 根据索引动态获取角色实例
        PlayerCharacter pc = battleManager.players[playerIndex];

        // 2. 检查数据是否有效
        if (pc == null || pc.baseData == null) return;

        // 3. 请求 TooltipManager 显示这个角色的基础数据
        tooltipManager.ShowTooltip(pc.baseData);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // (无论如何，鼠标离开时都应该隐藏)
        if (tooltipManager != null)
        {
            tooltipManager.HideTooltip();
        }
    }
}