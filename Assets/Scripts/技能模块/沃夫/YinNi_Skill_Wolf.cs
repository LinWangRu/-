using UnityEngine;
using System.Collections;

/// <summary>
/// 【隐匿-沃夫】
/// (已修改: 添加了4秒超时逻辑)
/// </summary>
public class YinNi_Skill_Wolf : BaseSkill
{
    private YinNi_Data_Wolf skillData;
    private RPSDuelManager duelManager;

    public YinNi_Skill_Wolf(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (YinNi_Data_Wolf)data;
    }

    public override void OnBattleStart()
    {
        if (owner.battleManager != null)
        {
            // (*** 修正: 应该从 BattleManager 获取引用 ***)
            duelManager = owner.battleManager.rpsDuelManager;
        }
        if (duelManager == null)
        {
            Debug.LogError("【隐匿-沃夫】: 未能找到 RPSDuelManager!");
        }
        UpdateStatusUI();
    }

    // 钩子：检查是否能中断
    public override bool CanInterruptDamage(PlayerCharacter attacker, PlayerCharacter target, int damage)
    {
        return target == owner && attacker != owner;
    }

    // 钩子：处理中断
    public override IEnumerator HandleDamageInterrupt(
        PlayerCharacter attacker,
        PlayerCharacter target,
        int damage,
        DamageType type,
        ActionManager am,
        System.Action<InterruptResult> onHandledCallback)
    {
        bool doDodge = false; // (默认值为 false)

        if (owner.playerIndex == 0) // P0 真人玩家
        {
            string query = $"是否发动【闪避】?\n(是: 1v1猜拳 / 否: 减伤 {skillData.damageReduction} 点)";

            // (*** 核心修改：调用新方法 ***)
            // (4秒，超时默认返回 false，并清空 owner.statusTextUI)
            yield return am.RequestConfirmWithTimer(
                query,
                4.0f,
                false,
                owner.statusTextUI,
                (result) => {
                    doDodge = result;
                }
            );
        }
        else // AI 玩家
        {
            doDodge = (Random.Range(0, 2) == 0);
            Debug.Log($"[YinNi_Skill_WoFu] AI {owner.name} 决策: {doDodge}");
            yield return new WaitForSeconds(0.5f);
        }

        // (*** 以下执行逻辑不变 ***)
        if (doDodge)
        {
            if (duelManager == null)
            {
                onHandledCallback(new InterruptResult { CancelDamage = false, BypassReduction = false, ModifiedDamage = damage });
                yield break;
            }

            bool duelWon = false;
            duelManager.gameObject.SetActive(true);
            yield return duelManager.RunDuel(owner, attacker, (a_wins) => {
                duelWon = a_wins;
            });
            duelManager.gameObject.SetActive(false);

            if (duelWon)
            {
                Debug.Log($"[YinNi_Skill_WoFu] {owner.name} 闪避猜拳胜利!");
                onHandledCallback(new InterruptResult { CancelDamage = true, BypassReduction = false, ModifiedDamage = damage });
            }
            else
            {
                Debug.Log($"[YinNi_Skill_WoFu] {owner.name} 闪避猜拳失败!");
                onHandledCallback(new InterruptResult { CancelDamage = false, BypassReduction = true, ModifiedDamage = damage });
            }
        }
        else
        {
            Debug.Log($"[YinNi_Skill_WoFu] {owner.name} 选择不闪避, 减伤 {skillData.damageReduction}。");
            int finalDamage = damage;
            if (type != DamageType.True)
            {
                finalDamage = Mathf.Max(0, damage - skillData.damageReduction);
            }
            onHandledCallback(new InterruptResult { CancelDamage = false, BypassReduction = false, ModifiedDamage = finalDamage });
        }
    }

    private void UpdateStatusUI()
    {
        if (owner.statusTextUI != null)
        {
            // (*** 建议修改: 使用 += 会导致UI混乱 ***)
            // (我们假设 XueMai_Skill 正在管理 "【血脉】(剩余X次)")
            // (也许我们应该把这个【隐匿】状态加在第二行？)
            // (暂时保持原样，但你可能需要一个更好的UI管理器)
            owner.statusTextUI.text += "\n【隐匿】";
        }
    }
}