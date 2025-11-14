using UnityEngine;
using System.Collections.Generic; // 需要这个来使用 List

[CreateAssetMenu(fileName = "DuYong", menuName = "SkillData/Knight/DuYong")]
public class DuYong_Data : SkillData
{
    [Header("【独勇】战士形态数值")]
    public int warriorMaxHealth = 5; 
    public int warriorPhysDef = 1; 
    public int warriorMagDef = 1; 
    public int warriorHealAmount = 1; 


    public List<ActionType> warriorActions = new List<ActionType> {
        ActionType.Attack,
        ActionType.Heal
    };

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new DuYong_Skill(owner, this);
    }
}