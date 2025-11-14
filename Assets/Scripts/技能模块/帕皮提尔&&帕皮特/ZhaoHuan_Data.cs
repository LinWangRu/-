using UnityEngine;

[CreateAssetMenu(fileName = "ZhaoHuan", menuName = "SkillData/Pappiter/ZhaoHuan")]
public class ZhaoHuan_Data : SkillData
{
    [Header("【召唤】")]
    [Tooltip("拖拽 '帕皮特' 的 CharacterData 资产")]
    public CharacterData summonData; // (*** 拖拽 "帕皮特" 的角色数据到这里 ***)


    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new ZhaoHuan_Skill(owner, this);
    }
}