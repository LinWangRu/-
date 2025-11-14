using UnityEngine;
using System.Collections;

public class YinNi_Skill : BaseSkill
{
    private YinNi_Data skillData;
    private CiSha_Skill ciShaSkill;
    private RPSDuelManager duelManager;

    public YinNi_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (YinNi_Data)data;
    }

    public override void OnBattleStart()
    {
        if (owner.battleManager != null)
        {
            duelManager = owner.battleManager.rpsDuelManager;
        }
        if (duelManager == null)
        {
            Debug.LogError("【隐匿】: 未能找到 RPSDuelManager!");
        }
    }

    public override bool CanInterruptDamage(PlayerCharacter attacker, PlayerCharacter target, int damage)
    {
        return target == owner && attacker != owner;
    }

    public override IEnumerator HandleDamageInterrupt(
        PlayerCharacter attacker,
        PlayerCharacter target,
        int damage,
        DamageType type,
        ActionManager am,
        System.Action<InterruptResult> onHandledCallback)
    {
        if (ciShaSkill == null)
        {
            ciShaSkill = owner.GetSkill<CiSha_Skill>();
        }

        bool doDodge = false; // (默认值为 false)

        // 1. 决策 (AI vs Player)
        if (owner.playerIndex == 0)
        {
            string query = $"是否发动【闪避】?\n(是: 1v1猜拳 / 否: 减伤 {skillData.damageReduction} 点)";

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
        else
        {
            if (owner.currentHealth == 1)
            {
                doDodge = true;
                Debug.Log($"[YinNi_Skill] AI {owner.name} 体力为 1, 强制发动【闪避】!");
            }
            else
            {
                doDodge = (Random.Range(0, 2) == 0); 
                Debug.Log($"[YinNi_Skill] AI {owner.name} (体力: {owner.currentHealth}) 随机决策: {doDodge}");
            }
            yield return new WaitForSeconds(0.5f);
        }

        // 2. 执行 (逻辑不变)
        if (doDodge)
        {
            // --- 选项 B: 进行闪避 ---
            if (duelManager == null)
            {
                Debug.LogError("【隐匿】: RPSDuelManager 为 null!");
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
                Debug.Log($"[YinNi_Skill] {owner.name} 闪避猜拳胜利!");
                if (ciShaSkill != null)
                {
                    ciShaSkill.AddStack(ciShaSkill.GetData<CiSha_Data>().stacksToGainOnDodge);
                }
                onHandledCallback(new InterruptResult { CancelDamage = true, BypassReduction = false, ModifiedDamage = damage });
            }
            else
            {
                Debug.Log($"[YinNi_Skill] {owner.name} 闪避猜拳失败!");
                onHandledCallback(new InterruptResult { CancelDamage = false, BypassReduction = true, ModifiedDamage = damage });
            }
        }
        else
        {
            // --- 选项 A: 不进行闪避 ---
            Debug.Log($"[YinNi_Skill] {owner.name} 选择不闪避, 减伤 {skillData.damageReduction}。");

            int finalDamage = damage;
            if (type != DamageType.True)
            {
                finalDamage = Mathf.Max(0, damage - skillData.damageReduction);
            }

            onHandledCallback(new InterruptResult
            {
                CancelDamage = false,
                BypassReduction = false,
                ModifiedDamage = finalDamage
            });
        }
    }
}