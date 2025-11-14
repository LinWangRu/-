using UnityEngine;
using System.Collections.Generic;
using System.Linq; // 引入 Linq 以便我们使用 .FirstOrDefault()

/// <summary>
/// 这是一个 ScriptableObject 数据库，用于存储游戏中所有的 CharacterData 资产。
/// </summary>
[CreateAssetMenu(fileName = "CharacterDatabase", menuName = "GameData/Character Database")]
public class CharacterDatabase : ScriptableObject
{
    // 在 Inspector 中，将你所有的 CharacterData 资产拖到这个列表里
    public List<CharacterData> allCharacters;

    // 一个字典，用于在运行时快速通过名字查找
    // (我们将在 OnEnable 时自动构建它)
    private Dictionary<string, CharacterData> characterMap;

    private void OnEnable()
    {
        // 当游戏加载或脚本被编译时，构建这个字典
        characterMap = new Dictionary<string, CharacterData>();
        if (allCharacters == null) return;

        foreach (CharacterData character in allCharacters)
        {
            if (character == null) continue;

            // 使用 CharacterData 上的 'characterName' 字段作为 Key
            string key = character.characterName;

            if (string.IsNullOrEmpty(key))
            {
                Debug.LogError($"一个 CharacterData 资产没有设置 characterName！", character);
                continue;
            }

            if (characterMap.ContainsKey(key))
            {
                Debug.LogWarning($"CharacterDatabase 中有重复的名字: {key}！", character);
            }
            else
            {
                characterMap[key] = character;
            }
        }
    }

    /// <summary>
    /// 通过角色的名字 (在CharacterData中定义的) 获取资产
    /// </summary>
    /// <param name="name">角色名字 (Key)</param>
    /// <returns>找到的 CharacterData, 或 null</returns>
    public CharacterData GetCharacterByName(string name)
    {
        if (characterMap == null)
        {
            // 如果字典还没构建好，重新构建一次 (安全措施)
            OnEnable();
        }

        if (string.IsNullOrEmpty(name)) return null;

        if (characterMap.TryGetValue(name, out CharacterData character))
        {
            return character;
        }

        // 没找到
        Debug.LogError($"[CharacterDatabase] 无法找到名为 '{name}' 的角色数据！");
        return null;
    }
}