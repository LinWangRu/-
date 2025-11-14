using UnityEngine;
using System.Collections;

/// <summary>
/// 帕皮特尔的技能【召唤】(P4 方案)
/// (已修正：使用 OnRoundStart 钩子)
/// </summary>
public class ZhaoHuan_Skill : BaseSkill
{
    private ZhaoHuan_Data skillData;
    private int actionCounter = 0;
    private bool needsReSummon = false;

    // (*** 1. 新增：确保 OnBattleStart 只触发一次的标志 ***)
    private bool hasPerformedInitialSummon = false;

    public ZhaoHuan_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (ZhaoHuan_Data)data;
    }

    /// <summary>
    /// 钩子：战斗开始
    /// (这个钩子在 PlayerCharacter.Initialize 期间被调用，
    ///  我们把它留空，因为它太早了)
    /// </summary>
    public override void OnBattleStart()
    {
        // (*** 故意留空 ***)
        // 此钩子在 BattleManager 初始化 P1/P2/P3 之前触发，
        // 不适合用于召唤
    }

    /// <summary>
    /// (*** 2. 核心修改：逻辑移到 OnRoundStart ***)
    /// 这个钩子在 BattleManager.Start() 之后、第一回合开始时被调用
    /// </summary>
    public override IEnumerator OnRoundStart(ActionManager am)
    {
        // (*** 3. 检查是否是第一次触发 ***)
        if (!hasPerformedInitialSummon)
        {
            hasPerformedInitialSummon = true; // 标记为已执行

            if (skillData.summonData == null)
            {
                Debug.LogError("【召唤】技能缺少 帕皮特(SummonData) 的 CharacterData！");
                yield break; // 退出协程
            }

            Debug.Log("【召唤】: P0 (帕皮特尔) [OnRoundStart] 触发，召唤 P4 (帕皮特)！");

            // (*** 4. 执行召唤 ***)
            owner.battleManager.SpawnP4Summon(skillData.summonData, owner.teamIndex);
        }

        // (*** 5. 必须调用 base 或 yield break ***)
        yield break;
    }


    // --- (以下 "重新召唤" 的逻辑保持不变) ---

    /// <summary>
    /// 钩子：每当有角色死亡时
    /// </summary>
    public override void OnOtherCharacterDeath(PlayerCharacter deceased)
    {
        // 检查死亡的是否是 P4 (索引 4)
        if (deceased.playerIndex == 4)
        {
            Debug.Log("【召唤】: 检测到 P4 (帕皮特) 死亡。开始行动计数...");
            needsReSummon = true;
            actionCounter = 0;
        }
    }

    /// <summary>
    /// 钩子：宿主 (P0) 获得行动权时
    /// </summary>
    public override IEnumerator OnActionChoice(ActionType action, ActionManager am, System.Action<bool> onHandled)
    {
        if (needsReSummon)
        {
            actionCounter++;
            Debug.Log($"【召唤】: P0 行动，计数器 = {actionCounter} / 2");
        }

        onHandled(false);
        yield break;
    }

    /// <summary>
    /// 钩子：回合结束时
    /// </summary>
    public override void OnRoundEnd()
    {
        if (needsReSummon && actionCounter >= 2)
        {
            Debug.Log("【召唤】: P0 已行动 2 次，在本轮末重新召唤 P4 (帕皮特)！");

            if (owner.battleManager.players[4] != null && owner.battleManager.players[4].currentHealth <= 0)
            {
                // (这个调用是正确的，使用 owner.teamIndex)
                owner.battleManager.SpawnP4Summon(skillData.summonData, owner.teamIndex);
                needsReSummon = false;
                actionCounter = 0;
            }
        }
    }
}