using UnityEngine;

[CreateAssetMenu(fileName = "ChongFeng", menuName = "SkillData/Knight/ChongFeng")]
public class ChongFeng_Data : SkillData
{
    [Header("【冲锋】")]
    public int attackBonus = 1; // 物理攻击增加1点

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new ChongFeng_Skill(owner, this);
    }
}