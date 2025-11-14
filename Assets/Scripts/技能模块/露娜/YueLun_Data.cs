using UnityEngine;

[CreateAssetMenu(fileName = "YueLun", menuName = "SkillData/Luna/YueLun")]
public class YueLun_Data : SkillData
{
    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new YueLun_Skill(owner, this);
    }
}
