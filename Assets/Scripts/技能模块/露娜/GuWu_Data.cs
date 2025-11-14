using UnityEngine;

[CreateAssetMenu(fileName = "GuWu", menuName = "SkillData/Luna/GuWu")]
public class GuWu_Data : SkillData
{
    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new GuWu_Skill(owner, this);
    }
}
