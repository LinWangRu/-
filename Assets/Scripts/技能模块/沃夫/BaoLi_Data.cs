using UnityEngine;

[CreateAssetMenu(fileName = "BaoLi", menuName = "SkillData/WoFu/BaoLi")]
public class BaoLi_Data : SkillData
{
    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new BaoLi_Skill(owner, this);
    }

    [Header("¡¾±©ìå¡¿")]
    public int maxHpSteal = 1;
    public int healAmount = 1;
}
