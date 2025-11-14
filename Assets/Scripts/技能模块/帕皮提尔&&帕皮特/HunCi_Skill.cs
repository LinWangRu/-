using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 【魂刺】技能逻辑
/// </summary>
public class HunCi_Skill : BaseSkill
{
    private HunCi_Data skillData;

    public HunCi_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (HunCi_Data)data;
    }

    /// <summary>
    /// 钩子：当帕皮特 (P4) 选择行动时
    /// </summary>
    public override IEnumerator OnActionChoice(ActionType action, ActionManager am, System.Action<bool> onHandled)
    {
        // 1. 我们只关心 "攻击" 行动
        if (action != ActionType.Attack)
        {
            onHandled(false); // (例如，"回血" 行动将不受影响)
            yield break;
        }

        // 2. (*** 关键 ***) 告诉 ActionManager，这个技能已接管
        onHandled(true);
        Debug.Log("【魂刺】: 技能接管了 '攻击' 行动。");

         int damage = Mathf.FloorToInt(owner.currentHealth / 2.0f); 

        // 4. 请求玩家 (P0) 为 P4 选择一个目标
        PlayerCharacter target = null;
        yield return am.RequestTargetWithTimer(
            owner, // (目标筛选基于 P4 的位置和距离)
            skillData.targetingTime,
            owner.statusTextUI, // (在 P4 的状态栏显示计时器)
            (selectedTarget) => {
                target = selectedTarget;
            }
        );

        if (target == null)
        {
            Debug.Log("【魂刺】: (超时) 未能选择目标，攻击失败。");
            yield break;
        }

        // 5. (*** 技巧 ***) 
        // 我们不能使用 BattleManager.ProcessAttack()，因为它会读取 P4 的 0 攻击力。
        // 我们也不能使用 ProcessCounterDamage()，因为它会触发 OnBeforeTakeDamage，


        int originalAttack = owner.physicalAttack;
        owner.physicalAttack = damage; // (临时设置为计算出的伤害)

        Debug.Log($"【魂刺】: 帕皮特(P4) 对 {target.name} 发动攻击，伤害: {damage}");

        // (调用 BattleManager 的标准攻击流程，
        //  它现在会读取我们刚设置的 {damage} 作为物理伤害)
        yield return owner.battleManager.ProcessAttack(owner, target);

        // (*** 关键：改回来 ***)
        owner.physicalAttack = originalAttack;
    }
}