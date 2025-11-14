using UnityEngine;

[CreateAssetMenu(fileName = "MoHua", menuName = "SkillData/GuLan/MoHua")]
public class MoHua_Data : SkillData
{
    [Header("【魔化】")]
    public int buffDuration = 5;
    public int physicalAttackIncrease = 2;
    public int attackRangeIncrease = 1;
    // 体力当前视为无限 (我们用一个大数字作为代理)
    public int infiniteHealthProxy = 9999;
   

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new MoHua_Skill(owner, this);
    }
}