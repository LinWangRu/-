using UnityEngine;

/// <summary>
/// 【寒冰】的 SkillData 
/// </summary>
[CreateAssetMenu(fileName = "HanBing", menuName = "SkillData/YouJiAoNa/HanBing")]
public class HanBing_Data : SkillData
{
    [Header("【寒冰】参数")]

    [Tooltip("攻击命中【冰冻】目标时回复的体力") ]
    [Min(0)]
    public int healOnFrozenHit = 1;

    [Tooltip("【寒冷】转换为【冰冻】所需的层数") ]
    [Min(1)]
    public int stacksToFreeze = 3;

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new HanBing_Skill(owner, this);
    }
}
