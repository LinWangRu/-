using UnityEngine;

/// <summary>
/// 【斗志】技能的数据
/// </summary>
[CreateAssetMenu(fileName = "DouZhi", menuName = "SkillData/BaSaKa/DouZhi")]
public class Douzhi_Data : SkillData
{
    [Header("【斗志】效果")]
    [Tooltip("受到的伤害减少1点")]
    public int damageReduction = 1;

    [Tooltip("物理攻击增加1点 (由Buff实现)")]
    public int attackBonus = 1;

    /// <summary>
    /// 实现 SkillData 的抽象方法
    /// </summary>
    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new Douzhi_Skill(owner, this);
    }
}
