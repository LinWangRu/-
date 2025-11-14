using UnityEngine;
using System.Collections.Generic; // 必须引入

/// <summary>
/// 【冲击】技能的逻辑 (塔达加 V3)
/// 描述：自身每次受到非真实伤害时，会对敌方全体造成1点法术伤害（计算法防但不视为一次攻击）。
/// (替换 CiJia_Skill.cs)
/// </summary>
public class ChongJi_Skill : BaseSkill
{
    private ChongJi_Data skillData;
    private BattleManager bm; // 缓存 BattleManager

    public ChongJi_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (ChongJi_Data)data;
    }

    public override void OnBattleStart()
    {
        // (重要) 缓存 BattleManager
        this.bm = owner.battleManager;
    }

    // 钩子：在受到伤害 *之后*
    public override void OnAfterTakeDamage(PlayerCharacter attacker, int finalDamage, DamageType type)
    {
       // 1. 真实伤害不触发 
        if (type == DamageType.True) return;

        // 2. 没受到伤害不触发
        if (finalDamage <= 0) return;

        if (bm == null)
        {
            Debug.LogError("【冲击】: BattleManager 缓存丢失！");
            return;
        }

        // 3. 获取基础反伤值
        int baseReflectDamage = skillData.reflectDamage;
        if (baseReflectDamage <= 0) return;

        Debug.Log($"【冲击】触发！ {owner.name} 对敌方全体造成 {baseReflectDamage} 点法术伤害。");

        // 4. (核心) 遍历所有玩家
        foreach (PlayerCharacter target in bm.players)
        {
            // 5. 筛选出 "敌方"
            if (target == null || target.teamIndex == owner.teamIndex || target.currentHealth <= 0)
            {
                continue;
            }

            // 6. 获取目标(敌人)的法术防御
            int targetDefense = target.magicalDefense;

            // 7. 手动计算减去防御后的最终反伤
            int finalReflectDamage = Mathf.Max(0, baseReflectDamage - targetDefense);

            if (finalReflectDamage <= 0)
            {
                Debug.Log($"【冲击】: 对 {target.name} 的伤害被法术防御完全抵消。");
                continue; // 跳到下一个敌人
            }

            // 8. (核心) 调用 TakeCounterDamage (不视为攻击)
            target.TakeCounterDamage(
                finalReflectDamage,
                DamageType.Magical, // 伤害类型是法术 (用于浮动文字颜色)
                owner               // 伤害来源是塔达加
            );
        }
    }
}