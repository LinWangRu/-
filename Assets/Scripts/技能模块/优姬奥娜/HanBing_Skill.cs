using UnityEngine;
using System.Collections;
using System.Collections.Generic; // (需要 List)

/// <summary>
/// 【优姬奥娜】的技能 - 【寒冰】 
/// </summary>
public class HanBing_Skill : BaseSkill
{
    private HanBing_Data skillData;

    public HanBing_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (HanBing_Data)data;
    }

    /// <summary>
    /// (组件 4) 每轮开始时，检查【寒冷】层数 
    /// </summary>
    public override IEnumerator OnRoundStart(ActionManager am)
    {
        // (安全检查) 确保 BattleManager 可用
        if (owner.battleManager == null)
        {
            Debug.LogError("[HanBing_Skill] BattleManager 引用为空!");
            yield break;
        }

        // 复制一份玩家列表，以防在迭代时发生变化
        List<PlayerCharacter> playersToCheck = new List<PlayerCharacter>(owner.battleManager.players);

        foreach (PlayerCharacter pc in playersToCheck)
        {
            if (pc == null || pc.currentHealth <= 0) continue;

            // (使用 BuffManager 的新方法)
            // 统计该角色有多少【寒冷】印记
            int stacks = pc.BuffManager.CountBuffInstances(HanLeng_Debuff.BUFF_NAME);

            // (来自 优姬奥娜.txt: "...达到3层时") 
            if (stacks >= skillData.stacksToFreeze)
            {
                Debug.Log($"[HanBing_Skill] {pc.name} 有 {stacks} 层【寒冷】，正在转换为【冰冻】...");

                // (来自 优姬奥娜.txt: "移除其身上的【寒冷】印记") 
                // (使用 BuffManager 的新方法)
                pc.BuffManager.RemoveAllBuffInstances(HanLeng_Debuff.BUFF_NAME);

                // (来自 优姬奥娜.txt: "令其进入【冰冻】状态") 
                // (BingDong_Debuff 持续1轮)
                pc.BuffManager.AddBuff(new BingDong_Debuff(pc, 1));
            }
        }

        yield break;
    }

    /// <summary>
   /// (组件 1 & 2) 攻击命中时 
    /// </summary>
    public override void OnAttackHit(PlayerCharacter target)
    {
        // (来自 优姬奥娜.txt: "会对其施加1层【寒冷】印记") 
        if (target != null && target.currentHealth > 0)
        {
            target.BuffManager.AddBuff(new HanLeng_Debuff(target));

        }
    }

    /// <summary>
   /// (组件 3) 受到非真实伤害时 
    /// </summary>
    public override void OnAfterTakeDamage(PlayerCharacter attacker, int finalDamage, DamageType type)
    {
        // (来自 优姬奥娜.txt: "自身每次受到非真实伤害") 
        if (type == DamageType.True)
        {
            return;
        }

        // (来自 优姬奥娜.txt: "会对伤害来源施加1层【寒冷】印记") 
        if (attacker != null && attacker.currentHealth > 0)
        {
            // 确保不对自己施加
            if (attacker == owner) return;

            Debug.Log($"[HanBing_Skill] 因受到伤害，对 {attacker.name} 施加【寒冷】。");
            attacker.BuffManager.AddBuff(new HanLeng_Debuff(attacker));
        }
    }
}