using UnityEngine;
using System.Collections;

/// <summary>
/// 【穿刺】技能逻辑 (但丁)
/// (已修正: 严格按照 【决斗】 的计时器和猜拳  逻辑重构)
/// (已修正: 修复了未 'yield return ProcessAttack' 导致的竞态条件)
/// </summary>
public class ChuanCi_Skill : BaseSkill
{
    private bool isRangeBuffActive = false; // 用于 GetAttackRangeBonus

    public ChuanCi_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
    }

    // 1. 核心钩子：OnActionChoice
    public override IEnumerator OnActionChoice(ActionType action, ActionManager am, System.Action<bool> onHandled)
    {
        // 1. 检查是否点击了 "攻击"
        if (action != ActionType.Attack)
        {
            onHandled(false); // 不是攻击，技能不处理
            yield break;
        }

        // 2. 技能接管
        onHandled(true); // 告诉 ActionManager，本技能将处理后续所有逻辑
        Debug.Log("【穿刺】: 启动攻击流程...");
        isRangeBuffActive = false; // 重置状态

        // 3. (步骤A) 选择第一个目标 (使用常规距离)
        PlayerCharacter target1 = null;

        yield return am.RequestTargetWithTimer(
            owner,
            4.0f, // (你设置的4秒选择时间)
            owner.statusTextUI,
            (selectedTarget) => {
                target1 = selectedTarget; // 超时会自动随机
            }
        );

        if (target1 == null)
        {
            Debug.Log("【穿刺】: 玩家未选择目标或超时无合法目标，行动结束。");
            am.battleManager.EndActionPhase(); // 必须手动结束回合
            yield break;
        }

        // 4. (步骤B) 询问是否发动技能 (使用4秒计时器)
        bool useSkill = false;
        if (owner.currentHealth <= 1)
        {
            Debug.Log("【穿刺】: 体力不足 (<=1)，无法支付消耗。");
            useSkill = false;
        }
        else
        {
            yield return am.RequestConfirmWithTimer(
                $"【穿刺】\n是否消耗1点体力与 {target1.name} 猜拳？",
                4.0f,       // 4秒确认 (用户要求)
                false,      // 超时默认选 "否" (用户要求)
                owner.statusTextUI,
                (result) => {
                    useSkill = result;
                }
            );
        }

        // 5. (步骤C) 处理结果
        if (useSkill)
        {
            // --- (分支 1: 玩家同意使用技能) ---
            Debug.Log("【穿刺】: 支付1体力，开始1v1猜拳...");
            owner.TakeCounterDamage(1, DamageType.True, owner); // 支付1点体力

            // 5a. 进行 1v1 猜拳
            RPSDuelManager dm = am.battleManager.rpsDuelManager;
            dm.gameObject.SetActive(true);

            DuelResult duelResult = DuelResult.Tie; // 默认
            yield return dm.RunSingleDuel(
                owner,
                target1,
                (result) => {
                    duelResult = result;
                }
            );

            dm.gameObject.SetActive(false);

            // 5b. 根据猜拳结果行动
            if (duelResult == DuelResult.Win)
            {
                // --- (胜利) ---
                Debug.Log("【穿刺】: 猜拳胜利！获得无限距离和额外攻击！");

                isRangeBuffActive = true;

                // A. 攻击第一个目标
                // *** 修正 #1 ***
                yield return am.battleManager.ProcessAttack(owner, target1);

                // B. 选择第二个目标 (使用2秒计时器)
                PlayerCharacter target2 = null;
                yield return am.RequestTargetWithTimer(
                    owner,
                    2.0f, // 2秒思考时间 (用户要求)
                    owner.statusTextUI,
                    (selectedTarget) => {
                        target2 = selectedTarget; // 超时会自动随机
                    }
                );

                // C. 攻击第二个目标
                if (target2 != null)
                {
                    Debug.Log($"【穿刺】: 攻击额外目标 {target2.name}");
                    // *** 修正 #2 ***
                    yield return am.battleManager.ProcessAttack(owner, target2);
                }
                else
                {
                    Debug.Log("【穿刺】: 未选择额外目标或超时无合法目标。");
                }

                isRangeBuffActive = false;
            }
            else
            {
                // --- (平局或失败) ---
                Debug.Log("【穿刺】: 猜拳平局或失败，只进行常规攻击。");
                isRangeBuffActive = false;
                // *** 修正 #3 ***
                yield return am.battleManager.ProcessAttack(owner, target1);
            }
        }
        else
        {
            // --- (分支 2: 玩家拒绝使用技能或超时) ---
            Debug.Log("【穿刺】: 玩家跳过技能，执行常规攻击。");
            isRangeBuffActive = false;
            // *** 修正 #4 ***
            yield return am.battleManager.ProcessAttack(owner, target1);
        }

        // 6. (步骤D) 结束回合
        // (现在，这一行会安全地在所有攻击都完成后才被调用)
        am.battleManager.EndActionPhase();
    }

    // 2. 辅助钩子：GetAttackRangeBonus
    public override int GetAttackRangeBonus()
    {
        if (isRangeBuffActive)
        {
            return 99; // 99 视为 "无限距离"
        }
        return 0;
    }

    // 3. 确保回合结束时清除 Buff 状态
    public override void OnRoundEnd()
    {
        isRangeBuffActive = false;
    }
}