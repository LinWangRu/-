using UnityEngine;
using System.Collections; // (*** 1. 必需：引入协程 ***)

/// <summary>
/// 【月华】印记 (持续1轮)
/// (已修正：使用 OnBeforeTakeDamage 作为“被攻击”的触发器)
/// (已修正：现在会检查【孤舞】状态)
/// (已修正：添加 OnRoundStart 状态提示)
/// </summary>
public class YueHua_Active_Debuff : BaseDebuff
{
    public const string BUFF_NAME = "月华";

    public YueHua_Active_Debuff(PlayerCharacter target, int duration) : base(target, duration)
    {
        this.BuffName = BUFF_NAME;
    }

    public override void OnApply()
    {
        Debug.Log($"[YueHua] {target.name} 获得了【月华】，持续 {this.Duration} 轮。");
    }

    public override void OnRemove()
    {
        Debug.Log($"[YueHua] {target.name} 的【月华】消失了。");
    }

    // (*** OnRoundEnd() 和 IsFinished() 保持默认，使其持续1轮 ***)


    /// <summary>
    /// (*** ↓↓↓ 2. 新增：重写 OnRoundStart 方法 ↓↓↓ ***)
    /// 在回合开始时，显示4秒钟的状态提示
    /// </summary>
    public override System.Collections.IEnumerator OnRoundStart(ActionManager am)
    {
        if (target.statusTextUI == null || target.battleManager == null || target.battleManager.rpsGameManager == null)
        {
            yield break; // 缺少必要的引用
        }

        // --- 检查【孤舞】(GuWu) 状态 ---
        // (这段逻辑必须和 OnBeforeTakeDamage 中的保持一致)
        bool isGuWuGlobal = false;
        foreach (PlayerCharacter pc in target.battleManager.players)
        {
            if (pc != null && pc.currentHealth > 0)
            {
                GuWu_Skill guWu = pc.GetSkill<GuWu_Skill>();
                if (guWu != null && guWu.isGuWuActive) //
                {
                    isGuWuGlobal = true;
                    break;
                }
            }
        }

        // --- 检查奇偶回合 ---
        int currentRound = target.battleManager.rpsGameManager.GetCurrentRound();
        bool isOddRound = (currentRound % 2 != 0);

        // --- 准备UI ---
        string originalText = target.statusTextUI.text; // (A) 保存原始状态
        string newStatus = "";

        if (isGuWuGlobal)
        {
            newStatus = "【月华】: 奇偶效果均生效";
        }
        else if (isOddRound)
        {
            newStatus = "【奇数：额外受到真实伤害】";
        }
        else
        {
            newStatus = "【偶数：令攻击者回血】";
        }

        // (B) 覆写状态栏
        target.statusTextUI.text = newStatus;

        // (C) 等待4秒
        yield return new WaitForSeconds(1.5f);

        // (D) 恢复原始状态 (安全检查)
        // (只在 statusTextUI 仍然是我们的临时文本时才恢复它。
        //  如果其他技能（如冰盾）在此期间更新了UI，我们不能覆盖它。)
        if (target.statusTextUI != null && target.statusTextUI.text == newStatus)
        {
            target.statusTextUI.text = originalText;
        }
    }


    /// <summary>
    /// 核心：实现【月神】的奇偶回合效果
    /// </summary>
    public override void OnBeforeTakeDamage(PlayerCharacter attacker, ref int damage, DamageType type)
    {
        // 1. 无限循环修复
        if (attacker == target)
        {
            return;
        }

        if (target.battleManager == null || target.battleManager.rpsGameManager == null)
        {
            Debug.LogError("[YueHua_Active_Debuff] 无法访问 RPSGameManager!");
            return;
        }

        // 2. 检查【孤舞】状态
        bool isGuWuGlobal = false;
        foreach (PlayerCharacter pc in target.battleManager.players)
        {
            if (pc != null && pc.currentHealth > 0)
            {
                GuWu_Skill guWu = pc.GetSkill<GuWu_Skill>();
                if (guWu != null && guWu.isGuWuActive) //
                {
                    isGuWuGlobal = true;
                    break;
                }
            }
        }

        // 3. 获取基础回合数
        int currentRound = target.battleManager.rpsGameManager.GetCurrentRound();
        bool isOddRound = (currentRound % 2 != 0);
        bool isEvenRound = !isOddRound;

        // 4. 应用【孤舞】效果
        if (isGuWuGlobal)
        {
            Debug.Log("[YueHua] 【孤舞】激活，奇偶效果同时触发！");
            isOddRound = true;
            isEvenRound = true;
        }

        // 5. 执行奇数效果
        if (isOddRound)
        {
            Debug.Log($"[YueHua] 奇数效果触发! {target.name} 额外受到 1 点真实伤害。");
            target.TakeCounterDamage(1, DamageType.True, target);
        }

        // 6. 执行偶数效果
        if (isEvenRound)
        {
            if (attacker != null && attacker.currentHealth > 0)
            {
                Debug.Log($"[YueHua] 偶数效果触发! {attacker.name} 回复 1 点体力。");
                attacker.Heal(1);
            }
        }
    }
}