using UnityEngine;

/// <summary>
/// 【圣祈】的 SkillData
/// </summary>
[CreateAssetMenu(fileName = "ShengQi", menuName = "SkillData/YouJiAoNa/ShengQi")]
public class ShengQi_Data : SkillData
{
    [Header("【圣祈】参数")]

    [Tooltip("死亡时对敌方全场造成的法术伤害")]
    [Min(0)]
    public int aoeDamage = 1; // 

    [Tooltip("用于玩家选择目标的延迟（秒），等待AOE伤害结算")]
    public float choiceDelay = 1.0f;

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new ShengQi_Skill(owner, this);
    }
}
