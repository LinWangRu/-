// DuYong_Skill.cs
using UnityEngine;
using System.Collections.Generic; // <-- 确保引入

public class DuYong_Skill : BaseSkill
{
    private DuYong_Data skillData;
    private bool hasSwitched = false;

    public DuYong_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (DuYong_Data)data;
    }

    public override void OnAfterTakeDamage(PlayerCharacter attacker, int finalDamage, DamageType type)
    {
        if (owner.currentHealth <= 0 && !hasSwitched)
        {
            hasSwitched = true;
            Debug.Log("【独勇】触发! 切换到战士形态!");

            if (owner.statusTextUI != null)
            {
                owner.statusTextUI.text = "【独勇】切换形态!";
            }


            // 2. 更新实时数据 (PlayerCharacter 实例)
            owner.currentMaxHealth = skillData.warriorMaxHealth;
            owner.currentActionHealAmount = skillData.warriorHealAmount;
            owner.currentAvailableActions = new List<ActionType>(skillData.warriorActions); // (创建新List)

            // 3. 更新其他实时数值
            owner.physicalDefense = skillData.warriorPhysDef;
            owner.magicalDefense = skillData.warriorMagDef;

            // 4. 回复体力
            owner.currentHealth = skillData.warriorMaxHealth;
            Debug.Log($"{owner.name} 回复体力至 {owner.currentHealth}");

            // 5. 更新UI
            owner.UpdateHealthUI();

            // 6. 移除所有旧Buff (例如【冲锋】)
            owner.BuffManager.ClearAllBuffs();

            // (*** 修复Bug 1: 移除【冲锋】技能 ***)
            // (!!! 假设【冲锋】技能的类名是 ChongFeng_Skill !!!)
            // (!!! 如果类名不同，请修改 'ChongFeng_Skill' !!!)
            owner.RemoveSkill<ChongFeng_Skill>();
        }
    }
}