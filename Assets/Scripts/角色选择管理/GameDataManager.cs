using UnityEngine;

/// <summary>
/// (已修改)
/// 一个持久化的单例 (Singleton) 管理器。
/// (新功能) 使用一个数组来存储所有4个角色的选择。
/// </summary>
public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance;

    // 使用一个数组来存储P0, P1, P2, P3的选择
    public string[] SelectedCharacterNames = new string[4];

    // (旧的 PlayerOneCharacterName 变量已被移除)

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}