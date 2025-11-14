using UnityEngine;

[CreateAssetMenu(fileName = "FuHuo", menuName = "SkillData/DeGuLa/FuHuo")]
public class FuHuo_Data : SkillData
{
    // 将设计文档中的值填入 
    public int reviveHealth = 4;
    public int buffDuration = 5;
    public int buffAttackIncrease = 1;

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new FuHuo_Skill(owner, this);
    }
}