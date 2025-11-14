using UnityEngine;

/// <summary>
/// 【嗜血】技能的运行时逻辑
/// </summary>
public class ShiXue_Skill : BaseSkill
{
    // 构造函数
    public ShiXue_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        // 这是一个被动技能，不需要在 OnBattleStart 中做什么
    }

    // 钩子：当【攻击命中】时 (由 BattleManager.ProcessAttack 调用)
    public override void OnAttackHit(PlayerCharacter target)
    {
        int healAmount = 1;

        if (owner.BuffManager.HasBuff("FuHuoBuff"))
        {
            healAmount += 1; // 额外回复 1 点 
            Debug.Log($"【嗜血】: {owner.name} 触发 (复活Buff生效)，回复 {healAmount} 体力。");
        }
        else
        {
            Debug.Log($"【嗜血】: {owner.name} 触发，回复 {healAmount} 体力。");
        }

        // 3. 执行治疗
        owner.Heal(healAmount); //
    }
}