using UnityEngine;

/// <summary>
/// 技能的数据模板 (ScriptableObject)
/// 这是一个抽象基类，所有技能数据SO都应继承它
/// </summary>
public abstract class SkillData : ScriptableObject
{
    [Header("技能基础信息")]
    public string skillName;
    [TextArea(3, 5)]
    public string description;
    public Sprite skillIcon;
    public string specialActionButtonImageName;

    /// <summary>
    /// 工厂方法：创建一个该技能的运行时逻辑实例
    /// </summary>
    /// <param name="owner">拥有此技能的角色</param>
    /// <returns>技能逻辑实例</returns>
    public abstract BaseSkill CreateSkill(PlayerCharacter owner);
}