using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 定义玩家可用的操作
/// </summary>
public enum ActionType
{
    Attack,
    Heal,
    Special
}

[CreateAssetMenu(fileName = "NewCharacter", menuName = "GameData/Character")]
public class CharacterData : ScriptableObject
{
    [Header("角色标识")]
    public string characterName;
    public Sprite characterIcon; // 选角界面和战斗UI可能需要

    [Header("战斗立绘")]
    [Tooltip("请填写 Resources/Image/Character/ 文件夹下的图片名称 (无需后缀)")]
    public string characterImage; 

    [Header("核心数值")]
    public int physicalAttack;
    public int magicalAttack;
    public int initialHealth;
    public int maxHealth; // '无限'体力可以设置为 99999 或 int.MaxValue
    public int physicalDefense;
    public int magicalDefense;
    public int attackRange;

    [Header("行动选项")]
    public int actionHealAmount; 
    public List<ActionType> availableActions; 

    [Header("角色技能列表")]

    public List<SkillData> characterSkills;
}