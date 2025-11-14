using UnityEngine;

public class MiYao_Skill : BaseSkill
{
    private MiYao_Data skillData;
    private int currentStacks = 0;

    public MiYao_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        // 将通用的 SkillData 转换为具体的 MiYao_Data
        this.skillData = (MiYao_Data)data;
    }

    // 钩子：当拥有者攻击命中目标时
    public override void OnAttackHit(PlayerCharacter target)
    {
        currentStacks++;
        Debug.Log($"【秘药】: {owner.name} 攻击命中, 获得1层, 总计 {currentStacks} 层。");
        UpdateStatusUI();
    }

    // 钩子：回合结束时
    public override void OnRoundEnd()
    {
        if (currentStacks >= skillData.stacksToTrigger)
        {
            Debug.Log($"【秘药】: {owner.name} 达到 {currentStacks} 层, 触发治疗！");

            // 消耗所有【秘药】
            currentStacks = 0;

            // 令自身回复体力
            owner.Heal(skillData.healAmount);

            UpdateStatusUI();
        }
    }

    // 辅助函数：更新UI上的层数显示
    private void UpdateStatusUI()
    {
        if (owner.statusTextUI != null)
        {
            if (currentStacks > 0)
            {
                // (类似于 FengBao_Skill.cs 中的UI更新)
                owner.statusTextUI.text = $"【秘药】: {currentStacks} 层";
            }
            else
            {
                owner.statusTextUI.text = ""; // 没有层数时清空
            }
        }
    }
}