using UnityEngine;

/// <summary>
/// 【嘲讽】 Debuff 逻辑 (塔达加 V3)
/// 1. 不能行动回血
/// 2. 攻击只能选施法者
/// 3. (光环) 当自己被攻击时，(如果来自【讥笑】) 治疗施法者
/// </summary>
public class Taunt_Buff : BaseDebuff
{
    public PlayerCharacter Caster { get; private set; } // 施加嘲讽的人 (塔达加)
    public BaseSkill CasterSkill { get; private set; } // 施法技能 (讥笑)
    private bool removedHeal = false;

    // 构造函数
    public Taunt_Buff(PlayerCharacter target, int duration, PlayerCharacter caster, BaseSkill casterSkill) : base(target, duration)
    {
        BuffName = "嘲讽";
        this.Caster = caster;
        this.CasterSkill = casterSkill; // 存储施法技能
    }

    public override void OnApply()
    {
        // 效果1：禁止 "行动回血"
        if (target.currentAvailableActions.Contains(ActionType.Heal))
        {
            target.currentAvailableActions.Remove(ActionType.Heal);
            removedHeal = true;
            Debug.Log($"【嘲讽】: {target.name} 无法使用 [行动回血]");
        }
    }

    public override void OnRemove()
    {
        // 效果1 移除：归还 "行动回血"
        if (removedHeal && target.baseData.availableActions.Contains(ActionType.Heal))
        {
            if (!target.currentAvailableActions.Contains(ActionType.Heal))
            {
                target.currentAvailableActions.Add(ActionType.Heal);
            }
            Debug.Log($"【嘲讽】结束: {target.name} 恢复 [行动回血]");
        }
    }


    public override void OnBeforeTakeDamage(PlayerCharacter attacker, ref int damage, DamageType type)
    {
        // 1. 检查施法者 (塔达加) 是否在场且技能是否为【讥笑】
        if (Caster == null || Caster.currentHealth <= 0 || !(CasterSkill is JiXiao_Skill))
        {
            return; // 塔达加阵亡，或这不是讥笑的嘲讽，光环失效
        }

        Debug.Log($"【讥笑】光环: {target.name} 被攻击， {Caster.name} 回复了 1 点体力。");
        Caster.Heal(1);
    }
}