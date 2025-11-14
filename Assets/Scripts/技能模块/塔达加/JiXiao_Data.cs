using UnityEngine;

/// <summary>
/// 【讥笑】技能的数据 (塔达加) 
/// </summary>
[CreateAssetMenu(fileName = "JiXiao", menuName = "SkillData/Tadaka/JiXiao")]
public class JiXiao_Data : SkillData
{
    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new JiXiao_Skill(owner, this);
    }
}
