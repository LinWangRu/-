using UnityEngine;

/// <summary>
/// 【露娜】的技能 - 【月神】 
/// </summary>
public class YueShen_Skill : BaseSkill
{
    public YueShen_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
    }

    /// <summary>
    /// (触发 1) 自身每次攻击命中目标时 (保持不变)
    /// </summary>
    public override void OnAttackHit(PlayerCharacter target)
    {
        // "会令其下一轮开始时获得【月华】印记" 
        if (target != null && target.currentHealth > 0)
        {
            Debug.Log($"[YueShen_Skill] 攻击命中 {target.name}，施加【月华(待定)】。");

            // 施加1轮的 "Pending" Debuff
            target.BuffManager.AddBuff(new YueHua_Pending_Debuff(target));
        }
    }

    /// <summary>
    /// (*** ↓↓↓ 触发 2 已修改 ↓↓↓ ***)
    /// 自身每次“被攻击”时 (使用 OnBeforeTakeDamage 钩子)
    /// </summary>
    public override void OnBeforeTakeDamage(PlayerCharacter attacker, ref int damage, DamageType type)
    {
        // "会令伤害来源下一轮开始时获得【月华】印记" 

        // 确保伤害来源有效，且不是自己
        if (attacker != null && attacker.currentHealth > 0 && attacker != owner)
        {
            Debug.Log($"[YueShen_Skill] 受到 {attacker.name} 攻击，施加【月华(待定)】。");

            // 施加1轮的 "Pending" Debuff
            attacker.BuffManager.AddBuff(new YueHua_Pending_Debuff(attacker));
        }
    }
}