using UnityEngine;

/// <summary>
/// 【魔枪】技能逻辑 (但丁)
/// (已更新: 现在从 MoQiang_Data 读取伤害值)
/// </summary>
public class MoQiang_Skill : BaseSkill
{
    // (*** 新增 ***)
    // 存储特定类型的 Data 引用
    private MoQiang_Data skillData;

    public MoQiang_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (MoQiang_Data)data;
    }

    // 核心钩子：OnAttackHit
    public override void OnAttackHit(PlayerCharacter target)
    {
        if (target == null || target.currentHealth <= 0)
        {
            return;
        }

        // 不再硬编码 '1'，而是从 skillData 中读取
        int damage = skillData.extraDamage;

        if (damage <= 0) return;

        Debug.Log($"【魔枪】触发！对 {target.name} 造成 {damage} 点法术伤害。");

        // 设为法术伤害 (DamageType.Magical)
        target.TakeCounterDamage(damage, DamageType.Magical, owner);
    }
}
