using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// 【讥笑】技能的逻辑 (塔达加)
/// (已更新至 V2 版，并传递 'this' 给 Buff)
/// (已修正: 添加了 ImageName)
/// </summary>
public class JiXiao_Skill : BaseSkill
{
    public JiXiao_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
    }

    // (*** ↓↓↓ 核心修改 ↓↓↓ ***)
    // 1. 让 "特殊" 按钮显示为 "讥笑" (已修正)
    public override SpecialActionUIInfo GetSpecialActionUIInfo()
    {
        return new SpecialActionUIInfo
        {
            ActionName = "讥笑",
            ImageName = "讥笑" // (新增) 假设图片资源名称为 "讥笑"
        };
    }
    // (*** ↑↑↑ 核心修改结束 ↑↑↑ ***)


    // 2. 核心：接管 "特殊" 按钮
    public override IEnumerator OnActionChoice(ActionType action, ActionManager am, System.Action<bool> onHandled)
    {
        if (action != ActionType.Special)
        {
            onHandled(false);
            yield break;
        }

        onHandled(true);
        Debug.Log("【讥笑】: 启动索敌...");

        List<PlayerCharacter> validTargets = GetValidTargets(am.battleManager);
        if (validTargets.Count == 0)
        {
            Debug.Log("【讥笑】: 没有任何敌人在其攻击范围内有你。");
            am.battleManager.EndActionPhase();
            yield break;
        }

        PlayerCharacter target = null;
        if (owner.playerIndex == 0) // P0 玩家
        {
            yield return am.RequestTargetFromList(
                validTargets,
                "【讥笑】: 选择一个目标",
                4.0f,
                (selected) => { target = selected; }
            );
        }
        else // AI
        {
            target = validTargets[Random.Range(0, validTargets.Count)];
        }

        if (target == null)
        {
            Debug.Log("【讥笑】: 未选择目标。");
            am.battleManager.EndActionPhase();
            yield break;
        }

        Debug.Log($"【讥笑】: {owner.name} 成功嘲讽了 {target.name}！");

        // 效果1：给敌人施加【嘲讽】Debuff
        // (我们把 'this' (CasterSkill) 传递进去)
        target.BuffManager.AddBuff(new Taunt_Buff(target, 2, owner, this));

        // 6. 结束回合
        am.battleManager.EndActionPhase();
    }

    /// <summary>
    /// (辅助函数) 找出所有 "攻击范围内有你" 的敌人
    /// </summary>
    private List<PlayerCharacter> GetValidTargets(BattleManager bm)
    {
        List<PlayerCharacter> targets = new List<PlayerCharacter>();

        foreach (PlayerCharacter enemy in bm.players)
        {
            if (enemy == null || enemy == owner || enemy.teamIndex == owner.teamIndex || enemy.currentHealth <= 0)
            {
                continue;
            }

            int enemyRange = enemy.currentAttackRange + enemy.GetTotalAttackRangeBonus();
            int distance = bm.GetDynamicDistance(enemy, owner);

            if (distance <= enemyRange)
            {
                targets.Add(enemy);
            }
        }
        return targets;
    }
}