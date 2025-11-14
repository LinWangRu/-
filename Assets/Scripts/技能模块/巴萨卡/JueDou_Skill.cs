using UnityEngine;
using System.Collections;
using System.Collections.Generic; // 用于 List

/// <summary>
/// 【决斗】技能的逻辑实现
/// (已修改: 添加了计时器)
/// </summary>
public class JueDou_Skill : BaseSkill
{
    private JueDou_Data skillData;
    private int consecutiveUseCounter = 0;

    public JueDou_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (JueDou_Data)data;
    }

    /// <summary>
    /// 钩子：(由 PlayerCharacter.Broadcast_OnRoundStart 调用)
    /// </summary>
    public override IEnumerator OnRoundStart(ActionManager am)
    {
        // 1. 获取 battleManager 和 duelManager
        BattleManager bm = owner.battleManager;
        RPSDuelManager dm = bm.rpsDuelManager;
        if (dm == null)
        {
            Debug.LogError("【决斗】: 找不到 RPSDuelManager!");
            yield break;
        }

        // 2. 计算本轮 *如果* 使用，将消耗的体力 (x)
        int currentCost = consecutiveUseCounter + 1;

        // 3. 检查是否能支付代价
        bool canPayCost = (owner.currentHealth > currentCost);
        if (!canPayCost)
        {
            consecutiveUseCounter = 0; // 无法支付，中断连续
            yield break;
        }

        // 4. 检查是否有有效目标 (必须在询问前检查)
        List<PlayerCharacter> validTargets = GetValidTargets(bm);
        if (validTargets.Count == 0)
        {
            consecutiveUseCounter = 0; // 没有目标，中断连续
            yield break;
        }

        // 5. 决策 (AI vs Player)
        bool useSkill = false; // (默认 false)
        if (owner.playerIndex == 0) // P0 真人玩家
        {
            string query = $"是否发动【决斗】?\n(消耗 {currentCost} 点体力与一名敌人猜拳)";

            // (*** 核心修改 1: 使用 4 秒计时器 ***)
            yield return am.RequestConfirmWithTimer(
                query,
                4.0f,
                false, // 超时默认返回 false (不发动)
                owner.statusTextUI,
                (result) => {
                    useSkill = result;
                }
            );
        }
        else // AI 玩家
        {
            useSkill = (Random.Range(0, 2) == 0);
            Debug.Log($"[JueDou_Skill] AI {owner.name} 决策: {useSkill}");
            yield return new WaitForSeconds(0.5f); // 假装思考
        }

        // 6. 处理决策
        if (!useSkill)
        {
            consecutiveUseCounter = 0; // 玩家或AI选择不发动 (或超时)
            yield break;
        }

        // --- (*** 执行技能 ***) ---

        // 7. 技能已确认发动，累加计数器
        consecutiveUseCounter++;

        // 8. 选择目标
        PlayerCharacter target = null;
        if (owner.playerIndex == 0)
        {
            // (*** 核心修改 2: 使用 2 秒计时器 ***)
            yield return am.RequestTargetWithTimer(
                owner,
                2.0f, // 2秒思考时间
                owner.statusTextUI,
                (selectedTarget) => {
                    target = selectedTarget; // 超时会自动随机选择
                }
            );
        }
        else
        {
            target = validTargets[Random.Range(0, validTargets.Count)];
        }

        // (安全检查)
        if (target == null || target.currentHealth <= 0)
        {
            // (例如P0超时且AI也找不到合法目标)
            consecutiveUseCounter = 0;
            yield break;
        }

        Debug.Log($"[JueDou_Skill] {owner.name} 对 {target.name} 发动【决斗】! (消耗: {consecutiveUseCounter})");

        // 9. 支付代价
        owner.TakeCounterDamage(consecutiveUseCounter, DamageType.True, owner);

        // 10. 执行新的【单次决斗】
        dm.gameObject.SetActive(true);
        DuelResult duelResult = DuelResult.Lose;
        yield return dm.RunSingleDuel(owner, target, (result) => {
            duelResult = result;
        });
        dm.gameObject.SetActive(false);

        // 11. 结算: "若自身没输" (即 赢 或 平局)
        if (duelResult != DuelResult.Lose)
        {
            Debug.Log($"[JueDou_Skill] {owner.name} 决斗胜利 (或平局)! 执行攻击。");
            yield return bm.ProcessAttack(owner, target);
        }
        else
        {
            Debug.Log($"[JueDou_Skill] {owner.name} 决斗失败。");
        }
    }

    /// <summary>
    /// 辅助方法：获取所有攻击范围内的敌人
    /// </summary>
    private List<PlayerCharacter> GetValidTargets(BattleManager bm)
    {
        List<PlayerCharacter> targets = new List<PlayerCharacter>();
        int effectiveRange = owner.currentAttackRange + owner.GetTotalAttackRangeBonus();

        foreach (PlayerCharacter potentialTarget in bm.players)
        {
            if (potentialTarget == null) continue;
            if (potentialTarget.teamIndex == owner.teamIndex) continue;
            if (potentialTarget.currentHealth <= 0) continue;

            int distance = bm.GetDynamicDistance(owner, potentialTarget);
            if (distance <= effectiveRange)
            {
                targets.Add(potentialTarget);
            }
        }
        return targets;
    }
}