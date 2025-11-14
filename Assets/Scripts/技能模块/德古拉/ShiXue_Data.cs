using UnityEngine;

[CreateAssetMenu(fileName = "ShiXue", menuName = "SkillData/DeGuLa/ShiXue")]
public class ShiXue_Data : SkillData
{
    public int healAmount = 1;

    // (新) 添加此行以修复 'reviveBuffExtraHeal' 报错
    public int reviveBuffExtraHeal = 1;

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        // 创建逻辑实例
        return new ShiXue_Skill(owner, this);
    }
}
