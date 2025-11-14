// MaShu_Skill.cs
using UnityEngine;

public class MaShu_Skill : BaseSkill
{
    public MaShu_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        // ¹¹Ôìº¯Êý
    }

    public override int GetAttackRangeBonus()
    {

        return 1;
    }
}
