using UnityEngine;
using System.Collections;

public class FengBao_Skill : BaseSkill
{
    private FengBao_Data skillData;
    private int currentStacks = 0;

    public FengBao_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (FengBao_Data)data;
    }

    public override void OnBattleStart()
    {
        currentStacks = skillData.initialStacks;
        UpdateStatusUI();
        Debug.Log($"【风暴】: {owner.name} 获得 {currentStacks} 层。");
    }

    public override void OnOtherCharacterDeath(PlayerCharacter deceased)
    {
        currentStacks += skillData.gainStackOnKill;
        UpdateStatusUI();
        Debug.Log($"【风暴】: {deceased.name} 死亡, {owner.name} 获得1层, 总计 {currentStacks} 层。");
    }

    public override bool CanInterruptDamage(PlayerCharacter attacker, PlayerCharacter target, int damage)
    {
        if (currentStacks <= 0 || damage <= 0)
        {
            return false;
        }
        if (attacker == owner)
        {
            return false;
        }
        return true;
    }

    public override IEnumerator HandleDamageInterrupt(
        PlayerCharacter attacker,
        PlayerCharacter target,
        int damage,
        DamageType type,
        ActionManager am,
        System.Action<InterruptResult> onHandledCallback)
    {
        bool useSkill = false; // (默认值为 false)

        // 1. 决策 (AI vs Player)
        if (owner.playerIndex == 0) // P0 真人玩家
        {
            string query = $"是否消耗1层【风暴】\n(中断对 {target.name} 的 {damage} 点伤害)?";

            // (*** 核心修改 1：调用新方法 ***)
            // (4秒，超时默认返回 false，并清空 owner.statusTextUI)
            yield return am.RequestConfirmWithTimer(
                query,
                4.0f,
                false,
                owner.statusTextUI,
                (result) => {
                    useSkill = result;
                }
            );
        }
        else // AI 玩家
        {
            if (attacker.teamIndex == owner.teamIndex)
            {
                Debug.Log($"[中断] AI {owner.name} 决定不使用【风暴】，因为攻击来自队友 {attacker.name}。");
                useSkill = false;
            }
            else
            {
                // 攻击来自敌人，AI 自动同意使用
                Debug.Log($"[中断] AI {owner.name} 自动同意使用【风暴】 (中断来自 {attacker.name} 的伤害)。");
                useSkill = true;
            }
            yield return new WaitForSeconds(0.5f);
        }

        // 2. 执行
        if (useSkill)
        {
            Debug.Log($"[中断] {owner.name} 消耗【风暴】!");
            ConsumeStack(); // (内部已调用 UpdateStatusUI)

            // 2b. 请求目标 (【风暴】描述：选择自身攻击范围内的一个角色) 
            PlayerCharacter counterTarget = null;

            // (*** 核心修改 2：调用新方法 ***)
            // (2秒，超时随机选择，并清空 owner.statusTextUI)
            yield return am.RequestTargetWithTimer(
                owner,
                2.0f,
                owner.statusTextUI,
                (selectedTarget) => {
                    counterTarget = selectedTarget;
                }
            );

            // 2c. 应用反击
            ApplyCounterDamage(counterTarget);

            onHandledCallback(new InterruptResult { CancelDamage = true, BypassReduction = false, ModifiedDamage = damage });
        }
        else
        {
            Debug.Log($"[中断] {owner.name} 选择不发动【风暴】。");
            onHandledCallback(new InterruptResult { CancelDamage = false, BypassReduction = false, ModifiedDamage = damage });
        }
    }

    private void ConsumeStack()
    {
        currentStacks--;
        UpdateStatusUI();
    }

    private void ApplyCounterDamage(PlayerCharacter counterTarget)
    {
        if (counterTarget != null)
        {
            Debug.Log($"【风暴】反击: 对 {counterTarget.name} 造成 {skillData.counterDamage} 点真实伤害。");
            owner.battleManager.ProcessCounterDamage(owner, counterTarget, skillData.counterDamage);
        }
    }

    private void UpdateStatusUI()
    {
        if (owner.statusTextUI != null)
        {
            if (currentStacks > 0)
            {
                owner.statusTextUI.text = $"【风暴】: {currentStacks} 层";
            }
            else
            {
                owner.statusTextUI.text = "";
            }
        }
    }
}