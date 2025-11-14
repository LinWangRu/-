// MaShu_Data.cs
using UnityEngine;

[CreateAssetMenu(fileName = "MaShu_Data", menuName = "SkillData/Knight/MaShu")]
public class MaShu_Data : SkillData
{
    // 这个技能没有独特的数据，但我们仍需要这个类来创建技能实例
    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new MaShu_Skill(owner, this);
    }
}
