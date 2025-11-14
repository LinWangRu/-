using UnityEngine;
using System.Collections;

/// <summary>
/// 【露娜】的技能 - 【月轮】
/// </summary>
public class YueLun_Skill : BaseSkill
{
    public YueLun_Skill(PlayerCharacter owner, SkillData data) : base(owner, data) { }

    public override IEnumerator OnRoundStart(ActionManager am)
    {
        if (owner.battleManager == null || owner.battleManager.rpsGameManager == null)
        {
            yield break;
        }

        // 检查【孤舞】是否激活 
        bool guWuActive = false;
        GuWu_Skill guWuSkill = owner.GetSkill<GuWu_Skill>(); //
        if (guWuSkill != null)
        {
            guWuActive = guWuSkill.isGuWuActive; // (GuWu_Skill 会在 OnRoundStart 先设置好这个)
        }

        // 获取回合数
        int currentRound = owner.battleManager.rpsGameManager.GetCurrentRound();
        bool isOddRound = (currentRound % 2 != 0);

        bool hasOddBuff = owner.BuffManager.HasBuff(YueLun_Buff_Odd.BUFF_NAME);
        bool hasEvenBuff = owner.BuffManager.HasBuff(YueLun_Buff_Even.BUFF_NAME);

        if (guWuActive)
        {
            // "每一轮同时是奇数轮次和偶数轮次" 
            Debug.Log("[YueLun_Skill] 【孤舞】激活，同时获得奇偶增益。");
            if (!hasOddBuff)
            {
                owner.BuffManager.AddBuff(new YueLun_Buff_Odd(owner));
            }
            if (!hasEvenBuff)
            {
                owner.BuffManager.AddBuff(new YueLun_Buff_Even(owner));
            }
        }
        else
        {
            // 标准奇偶轮换 
            if (isOddRound)
            {
                // 奇数轮：移除偶数，添加奇数
                if (hasEvenBuff)
                {
                    owner.BuffManager.RemoveBuffInstance(YueLun_Buff_Even.BUFF_NAME);
                }
                if (!hasOddBuff)
                {
                    owner.BuffManager.AddBuff(new YueLun_Buff_Odd(owner));
                }
            }
            else // 偶数轮
            {
                // 偶数轮：移除奇数，添加偶数
                if (hasOddBuff)
                {
                    owner.BuffManager.RemoveBuffInstance(YueLun_Buff_Odd.BUFF_NAME);
                }
                if (!hasEvenBuff)
                {
                    owner.BuffManager.AddBuff(new YueLun_Buff_Even(owner));
                }
            }
        }
        yield break;
    }
}
