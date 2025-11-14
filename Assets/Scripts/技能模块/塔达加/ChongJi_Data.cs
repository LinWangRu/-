using UnityEngine;

/// <summary>
/// 【冲击】技能的数据 (塔达加 V3)
/// (替换 CiJia_Data.cs)
/// </summary>
[CreateAssetMenu(fileName = "ChongJi", menuName = "SkillData/Tadaka/ChongJi")]
public class ChongJi_Data : SkillData
{
    [Header("【冲击】效果")]
    [Tooltip("每次受到的非真实伤害时，对敌方全体造成的法术伤害")]
    public int reflectDamage = 1;

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new ChongJi_Skill(owner, this);
    }
}