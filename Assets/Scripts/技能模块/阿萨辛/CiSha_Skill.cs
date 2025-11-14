using UnityEngine;
using System.Collections;

public class CiSha_Skill : BaseSkill
{
    private CiSha_Data skillData;
    private int currentStacks = 0;

    public CiSha_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (CiSha_Data)data;
        UpdateStatusUI();
    }

    // (*** 核心 ***)
    // 钩子：在选择 "攻击" 时触发
    public override IEnumerator OnActionChoice(ActionType action, ActionManager am, System.Action<bool> onHandled)
    {
        // 1. 检查是否是 "Attack" 动作
        if (action != ActionType.Attack)
        {
            onHandled(false); // 不是Attack，我不处理
            yield break;
        }

        // 2. 检查是否有印记
        if (currentStacks > 0)
        {
            Debug.Log($"[CiSha_Skill] {owner.name} 消耗1层【刺杀】印记。");

            // 3. 消耗印记
            currentStacks--;
            UpdateStatusUI();

            // 4. 回复体力
            owner.Heal(skillData.healOnProc);

            // 5. 添加1回合的攻击Buff
            var attackBuff = new CiSha_Buff(
                owner,
                skillData.buffDuration,
                skillData.attackBuffOnProc
            );
            owner.BuffManager.AddBuff(attackBuff);
        }

        // 6. (*** 关键 ***)
        // 告诉 ActionManager: "我没处理完，请继续执行标准攻击流程"
        // (ActionManager 接下来会显示目标按钮)
        onHandled(false);
    }

    /// <summary>
    /// (*** 新增 ***) 
    /// 公共方法，供【隐匿】(YinNi_Skill) 调用
    /// </summary>
    public void AddStack(int amount)
    {
        currentStacks += amount;
        UpdateStatusUI();
        Debug.Log($"[CiSha_Skill] {owner.name} 获得 {amount} 层【刺杀】印记, 总计 {currentStacks} 层。");
    }

    // 辅助函数：更新UI
    private void UpdateStatusUI()
    {
        if (owner.statusTextUI != null)
        {
            if (currentStacks > 0)
            {
                owner.statusTextUI.text = $"【刺杀】: {currentStacks} 层";
            }
            else
            {
                owner.statusTextUI.text = ""; // 没有层数时清空
            }
        }
    }
}