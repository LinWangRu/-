using UnityEngine;

public class BaoLi_Skill : BaseSkill
{
    private BaoLi_Data skillData;

    private PlayerCharacter lastTarget = null;
    private int consecutiveAttacks = 0;

    public BaoLi_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (BaoLi_Data)data;
    }

    // 钩子：当拥有者攻击命中目标时
    public override void OnAttackHit(PlayerCharacter target)
    {
        if (target == lastTarget)
        {
            consecutiveAttacks++;
            Debug.Log($"【暴戾】: 连续攻击 {target.name}, 第 {consecutiveAttacks} 次。");
        }
        else
        {
            // 目标变了，重置
            lastTarget = target;
            consecutiveAttacks = 1;
            Debug.Log($"【暴戾】: 新目标 {target.name}, 第 1 次。");
        }

        // “连续两轮”意味着第二次攻击时触发
        if (consecutiveAttacks >= 2)
        {
            Debug.Log($"【暴戾】: 触发! 吸取 {target.name} {skillData.maxHpSteal} 点最大体力。");

            target.ModifyMaxHealth(-skillData.maxHpSteal);

            owner.Heal(skillData.healAmount);

            // 重置
            consecutiveAttacks = 0;
            lastTarget = null;
        }
    }

    // 钩子：回合结束时 (防止跨回合触发)
    public override void OnRoundEnd()
    {
        // 如果这轮没攻击，重置
        consecutiveAttacks = 0;
        lastTarget = null;
    }

    // (*** 新增 ***) 当技能被【血脉】添加时调用
    public override void OnBattleStart()
    {
        UpdateStatusUI();
    }

    private void UpdateStatusUI()
    {
        if (owner.statusTextUI != null)
        {
            owner.statusTextUI.text += "\n【暴戾】";
        }
    }
}