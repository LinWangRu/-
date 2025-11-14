using UnityEngine;

[CreateAssetMenu(fileName = "YinNi", menuName = "SkillData/ASaXin/YinNi")]
public class YinNi_Data : SkillData
{
    [Header("【隐匿】")]
    [Tooltip("不闪避时，受到的非真实伤害减免")]
    public int damageReduction = 1;

    // (100%伤害 和 猜拳获胜的逻辑在 YinNi_Skill.cs 中)

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new YinNi_Skill(owner, this);
    }
}
