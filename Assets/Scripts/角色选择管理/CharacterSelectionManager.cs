using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text;
using System.Collections.Generic; // 
using UnityEngine.SceneManagement; // 用于加载新场景

/// <summary>
/// 管理 CharcaterSelectScene 场景的UI和逻辑
/// </summary>
public class CharacterSelectionManager : MonoBehaviour
{
    [Header("数据引用")]
    [SerializeField]
    [Tooltip("请拖拽你项目中的 CharacterDatabase 资产文件")]
    private CharacterDatabase characterDatabase; //

    [Header("UI - 角色选择池")]
    [SerializeField]
    [Tooltip("请拖拽 'choicePanel' -> 'Container' (0) 到 (7)")]
    private Image[] choiceContainerImages; // 引用 8 个 Container 下的 Image

    [Header("UI - 玩家的选择")]
    [SerializeField]
    [Tooltip("请拖拽 'SelectPanel' -> 'PlayerImage' (它是一个Button)")]
    private Button playerConfirmButton; // PlayerImage (Button)

    [SerializeField]
    [Tooltip("请拖拽 'SelectPanel' -> 'PlayerImage' -> 'Text (TMP)'")]
    private TextMeshProUGUI playerNameText; // PlayerImage 下的 Text

    [SerializeField]
    [Tooltip("请拖拽 'Canvas' -> 'SkillText'")]
    private TextMeshProUGUI skillText; //

    [Header("场景设置")]
    [SerializeField]
    [Tooltip("你要加载的战斗场景的名称 (例如 'GameScene')")]
    private string gameSceneName = "GameScene";

    // 用于存储玩家当前悬停或选择的角色
    private CharacterData currentlySelectedCharacter;

    void Start()
    {
        if (characterDatabase == null)
        {
            Debug.LogError("CharacterDatabase 未在 Inspector 中指定!");
            return;
        }

        // 确保 GameDataManager 存在
        if (GameDataManager.Instance == null)
        {
            // 如果它不存在，自动创建一个
            new GameObject("GameDataManager").AddComponent<GameDataManager>();
        }

        // 1. 填充角色选择池
        PopulateChoicePanel();

        // 2. 设置确认按钮 (PlayerImage)
        // 默认禁用，直到玩家选择了一个角色
        playerConfirmButton.interactable = false;
        playerConfirmButton.onClick.AddListener(ConfirmSelection);

        // 3. 清理UI
        playerNameText.text = "请选择你的角色";
        skillText.text = "选择一个角色以查看技能";
        playerConfirmButton.GetComponent<Image>().color = new Color(0, 0, 0, 0);
    }

    /// <summary>
    /// 读取 CharacterDatabase 并填充 8 个 Container
    /// </summary>
    void PopulateChoicePanel()
    {
        // 我们不应该修改 CharacterDatabase 资产文件本身，所以我们创建一个新的 List
        List<CharacterData> charactersToDisplay = new List<CharacterData>(characterDatabase.allCharacters);

        int n = charactersToDisplay.Count;
        while (n > 1)
        {
            n--;
            // (使用 UnityEngine.Random)
            int k = Random.Range(0, n + 1); // 随机选择一个索引 (0 到 n 之间)

            // 交换元素
            CharacterData temp = charactersToDisplay[k];
            charactersToDisplay[k] = charactersToDisplay[n];
            charactersToDisplay[n] = temp;
        }

        for (int i = 0; i < choiceContainerImages.Length; i++)
        {
            Image containerImage = choiceContainerImages[i];

            if (i < charactersToDisplay.Count)
            {
                // 如果我们的(已排序的)列表中有足够的角色
                CharacterData charData = charactersToDisplay[i]; 

                containerImage.sprite = charData.characterIcon;
                containerImage.gameObject.SetActive(true);

                Button choiceButton = containerImage.GetComponent<Button>();
                if (choiceButton == null)
                {
                    choiceButton = containerImage.gameObject.AddComponent<Button>();
                }

                choiceButton.onClick.AddListener(() => OnCharacterSelected(charData));
            }
            else
            {
                containerImage.gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// 当玩家在中间池点击一个角色时调用
    /// (此方法保持不变)
    /// </summary>
    public void OnCharacterSelected(CharacterData selectedData)
    {
        currentlySelectedCharacter = selectedData;

        // 1. 更新 PlayerImage (Button) 上的图标
        playerConfirmButton.GetComponent<Image>().sprite = selectedData.characterIcon;
        playerConfirmButton.GetComponent<Image>().color = Color.white;

        // 2. 更新 PlayerImage 下的 TextMeshProUGUI
        playerNameText.text = selectedData.characterName;

        // 3. 更新 SkillText (使用 TooltipManager 的 StringBuilder 逻辑)
        StringBuilder sb = new StringBuilder();
        foreach (var skillData in selectedData.characterSkills)
        {
            if (skillData != null)
            {
                sb.AppendLine($"【{skillData.skillName}】"); 
                sb.AppendLine(skillData.description);
                sb.AppendLine();
            }
        }
        skillText.text = sb.ToString();

        // 4. 激活确认按钮
        playerConfirmButton.interactable = true;
    }

    /// <summary>
    /// 当玩家点击 PlayerImage 按钮 确认选择时调用
    /// (此方法保持不变)
    /// </summary>
    public void ConfirmSelection()
    {
        if (currentlySelectedCharacter == null) return;
        if (GameDataManager.Instance == null)
        {
            Debug.LogError("GameDataManager 实例未找到！");
            return;
        }

        GameDataManager.Instance.SelectedCharacterNames[0] = currentlySelectedCharacter.characterName;

        List<string> aiPool = new List<string>();
        foreach (CharacterData data in characterDatabase.allCharacters)
        {
            if (data.characterName != currentlySelectedCharacter.characterName)
            {
                aiPool.Add(data.characterName);
            }
        }

        // 3. (*** 新增逻辑 ***) 为P1, P2, P3 分配角色
        if (aiPool.Count > 0)
        {
            int randIndexP1 = Random.Range(0, aiPool.Count);
            GameDataManager.Instance.SelectedCharacterNames[1] = aiPool[randIndexP1];
            aiPool.RemoveAt(randIndexP1);
        }
        else
        {
            Debug.LogWarning("AI角色池已空，无法为P1分配！");
        }


        if (aiPool.Count > 0)
        {
            int randIndexP2 = Random.Range(0, aiPool.Count);
            GameDataManager.Instance.SelectedCharacterNames[2] = aiPool[randIndexP2];
            aiPool.RemoveAt(randIndexP2);
        }
        else
        {
            Debug.LogWarning("AI角色池已空，无法为P2分配！");
        }

        if (aiPool.Count > 0)
        {
            int randIndexP3 = Random.Range(0, aiPool.Count);
            GameDataManager.Instance.SelectedCharacterNames[3] = aiPool[randIndexP3];
        }
        else
        {
            Debug.LogWarning("AI角色池已空，无法为P3分配！");
        }

        Debug.Log($"[选角完成] P0: {GameDataManager.Instance.SelectedCharacterNames[0]}, P1: {GameDataManager.Instance.SelectedCharacterNames[1]}, P2: {GameDataManager.Instance.SelectedCharacterNames[2]}, P3: {GameDataManager.Instance.SelectedCharacterNames[3]}");
        SceneManager.LoadScene(gameSceneName);
    }
}