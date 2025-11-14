using UnityEngine;
using System.Collections;

/// <summary>
/// 【斗志】技能的逻辑
/// (已重构: 现在订阅 OnOwnerHealed 事件)
/// </summary>
public class Douzhi_Skill : BaseSkill
{
    private Douzhi_Data skillData;
    private bool isDouzhiActive = false;

    public Douzhi_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (Douzhi_Data)data;
    }

    // --- 注册的钩子 ---

    public override IEnumerator OnRoundStart(ActionManager am)
    {
        CheckAndApplyDouZhi();
        yield break;
    }

    public override void OnAfterTakeDamage(PlayerCharacter attacker, int finalDamage, DamageType type)
    {
        // 自身体力变化，立即重新检查
        CheckAndApplyDouZhi();
    }

    public override void OnOtherCharacterDeath(PlayerCharacter deceased)
    {
        // 场上血量格局变化，重新检查
        CheckAndApplyDouZhi();
    }

    public override void OnOwnerHealed(int amountHealed)
    {
        // 自身体力变化，立即重新检查
        CheckAndApplyDouZhi();
    }


    /// <summary>
    /// 钩子：在受到伤害前
    /// </summary>
    public override void OnBeforeTakeDamage(PlayerCharacter attacker, ref int damage, DamageType type)
    {
        if (isDouzhiActive)
        {
            if (type == DamageType.True) return;

            int finalReduction = skillData.damageReduction;
            damage = Mathf.Max(0, damage - finalReduction);

            Debug.Log($"[Douzhi_Skill] 【斗志】激活: {owner.name} 减免了 {finalReduction} 点伤害。");
        }
    }

    public override void OnOwnerDeath()
    {
        if (isDouzhiActive)
        {
            Debug.Log($"[Douzhi_Skill] {owner.name} 死亡，重置【斗志】。");
            owner.physicalAttack -= skillData.attackBonus;
            isDouzhiActive = false;
        }
    }

    // --- 核心逻辑 (无变化) ---

    /// <summary>
    /// 检查条件，并激活或移除【斗志】效果
    /// </summary>
    private void CheckAndApplyDouZhi()
    {
        // 1. 检查条件
        bool conditionMet = CheckIfOnlyLowestHealth();

        // 2. 状态机
        if (conditionMet && !isDouzhiActive)
        {
            Debug.Log($"[Douzhi_Skill] {owner.name} 体力唯一最低，激活【斗志】!");
            isDouzhiActive = true;
            owner.physicalAttack += skillData.attackBonus;
        }
        else if (!conditionMet && isDouzhiActive)
        {
            Debug.Log($"[Douzhi_Skill] {owner.name} 不再是体力唯一最低，移除【斗志】。");
            isDouzhiActive = false;
            owner.physicalAttack -= skillData.attackBonus;
        }
    }

    /// <summary>
    /// 检查： "当自身当前体力为全场唯一最低时"
    /// </summary>
    private bool CheckIfOnlyLowestHealth()
    {
        BattleManager bm = owner.battleManager;
        if (bm == null) return false;

        int myHealth = owner.currentHealth;
        if (myHealth <= 0) return false;

        int lowestHealth = int.MaxValue;
        int lowestHealthCount = 0;

        foreach (PlayerCharacter pc in bm.players)
        {
            if (pc == null || pc.currentHealth <= 0) continue;

            if (pc.currentHealth < lowestHealth)
            {
                lowestHealth = pc.currentHealth;
                lowestHealthCount = 1;
            }
            else if (pc.currentHealth == lowestHealth)
            {
                lowestHealthCount++;
            }
        }

        return (myHealth == lowestHealth) && (lowestHealthCount == 1);
    }
}