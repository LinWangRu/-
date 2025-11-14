using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // (*** 1. 必需：引入场景管理 ***)

public class BattleManager : MonoBehaviour
{
    [Header("游戏引用")]
    [SerializeField]
    public RPSGameManager rpsGameManager;
    [SerializeField]
    public ActionManager actionManager;
    [SerializeField]
    public RPSDuelManager rpsDuelManager;

    [Header("核心配置")]
    [SerializeField]
    private CharacterDatabase characterDatabase;
    [SerializeField]
    private string[] playerCharacterNames = new string[4];

    [Header("角色预制体")]
    public GameObject basePlayerPrefab;

    [Header("UI 引用 (按P0, P1, P2, P3，p4顺序)")]
    [SerializeField]
    private TextMeshProUGUI[] playerHealthTexts = new TextMeshProUGUI[5];
    [SerializeField]
    private TextMeshProUGUI[] playerStatusTexts = new TextMeshProUGUI[5];
    [SerializeField]
    private Image[] playerPortraitImages = new Image[5];

    [Header("Summon UI (P4)")]
    [SerializeField]
    [Tooltip("请拖拽 P4 (召唤物) 的UI父物体 (用于隐藏)")]
    private GameObject p4_UIParent;

    [Header("场景设置")]
    [SerializeField]
    [Tooltip("选角场景的名称")]
    private string characterSelectionSceneName = "CharacterSelectionScene";
    [SerializeField]
    [Tooltip("主菜单场景的名称")]
    private string menuSceneName = "MenuScene";

    [Header("Game Over UI")]
    [SerializeField]
    [Tooltip("请拖拽 'ResultPanel' 物体")]
    private GameObject resultPanel;
    [SerializeField]
    [Tooltip("请拖拽 'ResultPanel' 下的 'feedbackText' (Text TMP)")]
    private TextMeshProUGUI resultFeedbackText;
    [SerializeField]
    [Tooltip("请拖拽 'ResultPanel' -> 'ReStartButton'")]
    private Button restartButton;
    [SerializeField]
    [Tooltip("请拖拽 'ResultPanel' -> 'BackButton'")]
    private Button backButton;


    public PlayerCharacter[] players = new PlayerCharacter[5];

    private bool isGameFinished = false;

    private enum GameResult { Win, Lose, Draw }

    // (*** 核心修改 1 ***)
    void Start()
    {
        // --- (*** 核心修改 ***) ---
        if (GameDataManager.Instance != null)
        {
            // ... (从 GameDataManager 加载数据的逻辑保持不变) ...
            if (!string.IsNullOrEmpty(GameDataManager.Instance.SelectedCharacterNames[0]))
            {
                Debug.Log("BattleManager 正在从 GameDataManager 加载角色选择...");
                this.playerCharacterNames = GameDataManager.Instance.SelectedCharacterNames;
            }
            else
            {
                Debug.LogWarning("GameDataManager 数据为空。正在使用在 Inspector 中设置的默认角色。");
            }
        }
        else
        {
            Debug.LogWarning("GameDataManager 未找到。正在使用在 Inspector 中设置的默认角色。");
        }
        if (p4_UIParent != null)
        {
            p4_UIParent.SetActive(false);
        }

        if (rpsDuelManager == null)
        {
            Debug.LogError("BattleManager 未能关联 RPSDuelManager!");
            return;
        }
        // ... (其他 null 检查保持不变) ...
        if (characterDatabase == null)
        {
            Debug.LogError("BattleManager 未能关联 CharacterDatabase!");
            return;
        }

        CharacterData p0_Data = characterDatabase.GetCharacterByName(playerCharacterNames[0]);
        // ... (加载 P1, P2, P3 数据) ...
        CharacterData p1_Data = characterDatabase.GetCharacterByName(playerCharacterNames[1]);
        CharacterData p2_Data = characterDatabase.GetCharacterByName(playerCharacterNames[2]);
        CharacterData p3_Data = characterDatabase.GetCharacterByName(playerCharacterNames[3]);

        if (p0_Data == null || p1_Data == null || p2_Data == null || p3_Data == null)
        {
            Debug.LogError("一个或多个角色名字无法从 CharacterDatabase 中找到！请检查 GameDataManager 的选择。");
            return;
        }

        InitializePlayer(0, basePlayerPrefab, p0_Data, 0, playerHealthTexts[0], playerStatusTexts[0], playerPortraitImages[0]);
        // ... (初始化 P1, P2, P3) ...
        InitializePlayer(1, basePlayerPrefab, p1_Data, 1, playerHealthTexts[1], playerStatusTexts[1], playerPortraitImages[1]);
        InitializePlayer(2, basePlayerPrefab, p2_Data, 1, playerHealthTexts[2], playerStatusTexts[2], playerPortraitImages[2]);
        InitializePlayer(3, basePlayerPrefab, p3_Data, 0, playerHealthTexts[3], playerStatusTexts[3], playerPortraitImages[3]);

        // (*** 4. 新增：绑定按钮和隐藏面板 ***)
        if (resultPanel != null)
        {
            resultPanel.SetActive(false);
        }
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClick);
        }
        if (backButton != null)
        {
            backButton.onClick.AddListener(OnBackClick);
        }

        isGameFinished = false;
        StartRPSPhase();
    }
    void InitializePlayer(int index, GameObject prefab, CharacterData data, int team, TextMeshProUGUI healthTextUI, TextMeshProUGUI statusTextUI, Image portraitImageUI)
    {
        // ... (此函数的全部内容都保持不变) ...
        GameObject playerObj = Instantiate(prefab, GetPositionForPlayer(index), Quaternion.identity);

        if (portraitImageUI != null)
        {
            if (data != null && !string.IsNullOrEmpty(data.characterImage))
            {
                string imagePath = $"Image/Character/{data.characterImage}";
                Sprite characterSprite = Resources.Load<Sprite>(imagePath);
                if (characterSprite != null)
                {
                    portraitImageUI.sprite = characterSprite;
                    portraitImageUI.enabled = true;
                }
                else
                {
                    Debug.LogWarning($"[BattleManager] 未能在 'Resources/{imagePath}' 路径找到图片: {data.characterImage}");
                    portraitImageUI.enabled = false;
                }
            }
            else
            {
                Debug.LogWarning($"[BattleManager] 角色 {data.characterName} 的 CharacterData 中未配置 characterImage 字段。");
                portraitImageUI.enabled = false;
            }
            if (index != 0)
            {
                CharacterTooltipTrigger trigger = portraitImageUI.gameObject.GetComponent<CharacterTooltipTrigger>();
                if (trigger == null)
                {
                    trigger = portraitImageUI.gameObject.AddComponent<CharacterTooltipTrigger>();
                }
                trigger.playerIndex = index;
            }
        }
        else
        {
            Debug.LogWarning($"[BattleManager] 索引 {index} 的 playerPortraitImages 未在 Inspector 中设置。");
        }

        PlayerCharacter pc = playerObj.GetComponent<PlayerCharacter>();
        if (pc != null)
        {
            pc.Initialize(data, this, index, team, healthTextUI, statusTextUI);
            players[index] = pc;
        }
        else
        {
            Debug.LogError($"预制体 {prefab.name} 上没有找到 PlayerCharacter.cs 脚本!");
        }
    }
    public IEnumerator Broadcast_OnRoundStart()
    {
        // ... (此函数的全部内容都保持不变) ...
        foreach (PlayerCharacter pc in players)
        {
            if (pc != null && pc.currentHealth > 0)
            {
                yield return pc.Broadcast_OnRoundStart(this.actionManager);
            }
        }
    }


    public void StartRPSPhase()
    {
        if (isGameFinished) return;

        Debug.Log("====== 开始RPS猜拳阶段 ======");
        rpsGameManager.gameObject.SetActive(true);
        StartCoroutine(RunRoundCycle());
    }

    private IEnumerator RunRoundCycle()
    {
        yield return Broadcast_OnRoundStart();

        if (IsGameOver())
        {
            // IsGameOver() 内部已经调用了 HandleGameOver()
            yield break;
        }

        yield return rpsGameManager.RunRPSRound();
    }

    // ( ... StartActionPhase() ... 方法保持不变)
    public void StartActionPhase(int winnerIndex)
    {
        // ... (此函数的全部内容都保持不变) ...
        if (winnerIndex < 0 || winnerIndex >= players.Length)
        {
            Debug.Log($"====== 开始行动阶段: 无人获胜 (Index: {winnerIndex}) ======");
            Debug.Log($"跳过行动。");
            rpsGameManager.gameObject.SetActive(false);
            EndActionPhase();
            return;
        }

        Debug.Log($"====== 开始行动阶段: 玩家 {winnerIndex} 行动 ======");
        rpsGameManager.gameObject.SetActive(false);
        PlayerCharacter actor = players[winnerIndex];
        if (actor != null && actor.currentHealth > 0)
        {
            if (actor.BuffManager.HasBuff("冰冻"))
            {
                // 规则书决定：【冰冻】跳过行动
                Debug.Log($"[BattleManager] 玩家 {winnerIndex} ({actor.name}) 处于【冰冻】状态，行动权被跳过！");
                EndActionPhase();
                return;
            }
            actionManager.StartActionPhase(actor);
        }
        else
        {
            Debug.Log($"玩家 {winnerIndex} ({(actor != null ? actor.name : "N/A")}) 已经阵亡，跳过行动。");
            EndActionPhase();
        }
    }


    public void EndActionPhase()
    {
        StartCoroutine(TransitionToNextPhase());
    }

    private IEnumerator TransitionToNextPhase()
    {
        yield return null;
        while (actionManager.IsWaitingForChoice)
        {
            Debug.Log("[BattleManager] 正在等待 ActionManager 完成玩家选择...");
            yield return null; // 等待一帧
        }

        Debug.Log("[BattleManager] 玩家选择完成，开始结算回合结束。");
        foreach (PlayerCharacter pc in players)
        {
            if (pc != null && pc.currentHealth > 0)
            {
                pc.Broadcast_OnRoundEnd();
            }
        }
        if (IsGameOver())
        {
            // IsGameOver() 内部已经调用了 HandleGameOver()
            yield break;
        }
        else
        {
            rpsGameManager.PrepareForNewRound();
            StartRPSPhase(); //
        }
    }

    public IEnumerator ProcessAttack(PlayerCharacter attacker, PlayerCharacter target)
    {
        Debug.Log($"[结算] {attacker.name} 准备攻击 {target.name}");
        int distance = GetDynamicDistance(attacker, target);
        int effectiveRange = attacker.currentAttackRange + attacker.GetTotalAttackRangeBonus();
        if (distance > effectiveRange)
        {
            Debug.Log($"攻击失败: 距离 {distance} > 有效攻击距离 {effectiveRange} (基础: {attacker.currentAttackRange})");
            yield break;
        }
        DamageType damageType;
        int damageAmount = 0;
        if (attacker.physicalAttack > attacker.magicalAttack)
        {
            damageType = DamageType.Physical;
            damageAmount = attacker.physicalAttack;
        }
        else
        {
            // (如果法攻更高，或两者相等，均使用法术)
            damageType = DamageType.Magical;
            damageAmount = attacker.magicalAttack;
        }
        bool attackLanded = false;
        yield return StartCoroutine(target.TakeDamage(
            damageAmount,
            damageType,
            attacker,
            (landed) => {
                attackLanded = landed;
            }
        ));
        if (attackLanded)
        {
            attacker.Broadcast_OnAttackHit(target);
        }
        else
        {
            Debug.Log($"[结算] {attacker.name} 的攻击未命中 (被闪避)。");
        }
    }
    public void ProcessHeal_Standard(PlayerCharacter actor, PlayerCharacter target)
    {
        Debug.Log($"[结算] {actor.name} 正在执行标准治疗...");
        int healAmount = actor.currentActionHealAmount;
        PlayerCharacter finalTarget = target;
        actor.Broadcast_OnActionHeal(ref healAmount, ref finalTarget);
        if (finalTarget != null && finalTarget.currentHealth > 0)
        {
            finalTarget.Heal(healAmount);
        }
    }
    public void ProcessCounterDamage(PlayerCharacter attacker, PlayerCharacter target, int amount)
    {
        // ... (此函数的全部内容都保持不变) ...
        Debug.Log($"[风暴反击] {attacker.name} 对 {target.name} 造成 {amount} 真实伤害");
        target.TakeCounterDamage(amount, DamageType.True, attacker);
    }
    public IEnumerator CheckForDamageInterrupt(
        PlayerCharacter attacker,
        PlayerCharacter target,
        int damage,
        DamageType type,
        System.Action<InterruptResult> callback)
    {
        // ... (此函数的全部内容都保持不变) ...
        PlayerCharacter interrupter = null;
        BaseSkill interruptSkill = null;
        foreach (PlayerCharacter pc in players)
        {
            if (pc == null || pc.currentHealth <= 0) continue;
            if (pc == attacker) continue;
            BaseSkill skill = pc.CheckForDamageInterrupt(attacker, target, damage);
            if (skill != null)
            {
                interrupter = pc;
                interruptSkill = skill;
                break;
            }
        }
        if (interruptSkill != null)
        {
            Debug.Log($"[中断] {interruptSkill.GetData<SkillData>().skillName} 正在检查是否中断...");
            InterruptResult result = new InterruptResult();
            yield return interruptSkill.HandleDamageInterrupt(
                attacker,
                target,
                damage,
                type,
                actionManager,
                (r) => {
                    result = r;
                });
            callback(result);
            yield break;
        }
        callback(new InterruptResult
        {
            CancelDamage = false,
            BypassReduction = false,
            ModifiedDamage = damage
        });
    }


    // ( ... 广播 和 辅助方法 ... 保持不变)
    public void Broadcast_OnCharacterDeath(PlayerCharacter deceased)
    {
        foreach (PlayerCharacter pc in players)
        {
            if (pc != null && pc.currentHealth > 0 && pc != deceased)
            {
                pc.Broadcast_OnOtherCharacterDeath(deceased);
            }
        }
    }
    public int GetDynamicDistance(PlayerCharacter attacker, PlayerCharacter target)
    {
        List<PlayerCharacter> livingPlayers = new List<PlayerCharacter>();
        foreach (PlayerCharacter pc in players)
        {
            if (pc != null && pc.currentHealth > 0)
            {
                livingPlayers.Add(pc);
            }
        }
        int livingCount = livingPlayers.Count;
        if (livingCount <= 1) return 0;
        int attackerNewIndex = livingPlayers.IndexOf(attacker);
        int targetNewIndex = livingPlayers.IndexOf(target);
        if (attackerNewIndex == -1 || targetNewIndex == -1)
        {
            Debug.LogWarning("GetDynamicDistance: 攻击者或目标已死亡，无法计算距离。");
            return 99;
        }
        int diff = Mathf.Abs(attackerNewIndex - targetNewIndex);
        int distance = Mathf.Min(diff, livingCount - diff);
        return distance;
    }
    public int GetDistance(int playerA_idx, int playerB_idx)
    {
        // ... (此函数的全部内容都保持不变) ...
        int diff = Mathf.Abs(playerA_idx - playerB_idx);
        int distance = Mathf.Min(diff, 4 - diff);
        return distance;
    }
    public PlayerCharacter GetTeammate(int playerIndex)
    {
        // ... (此函数的全部内容都保持不变) ...
        if (playerIndex == 0) return players[3];
        if (playerIndex == 3) return players[0];
        if (playerIndex == 1) return players[2];
        if (playerIndex == 2) return players[1];
        return null;
    }
    public Vector3 GetPositionForPlayer(int index)
    {
        // ... (此函数的全部内容都保持不变) ...
        if (index == 0) return new Vector3(0, 0, 5);
        if (index == 1) return new Vector3(5, 0, 0);
        if (index == 2) return new Vector3(0, 0, -5);
        if (index == 3) return new Vector3(-5, 0, 0);
        if (index == 4) return new Vector3(5, 0, 5);
        return Vector3.zero;
    }

    public bool IsGameOver()
    {
        if (isGameFinished) return true;

        // (使用循环，不再硬编码 P0/P3 vs P1/P2)
        bool team0Alive = false;
        bool team1Alive = false;

        foreach (PlayerCharacter pc in players)
        {
            // (跳过 null (如P4未召唤) 或已死亡的单位)
            if (pc == null || pc.currentHealth <= 0)
            {
                continue;
            }

            if (pc.teamIndex == 0)
            {
                team0Alive = true;
            }
            else if (pc.teamIndex == 1) // (假设所有敌人都是 Team 1)
            {
                team1Alive = true;
            }
        }

        // (胜利/失败/平局的逻辑不变)
        if (!team0Alive && !team1Alive)
        {
            HandleGameOver(GameResult.Draw);
            return true;
        }
        if (team0Alive && !team1Alive)
        {
            HandleGameOver(GameResult.Win);
            return true;
        }
        if (!team0Alive && team1Alive)
        {
            HandleGameOver(GameResult.Lose);
            return true;
        }

        return false;
    }

    private void HandleGameOver(GameResult result)
    {
        // 标记游戏已结束
        isGameFinished = true;

        Debug.Log("!!!!!! 游戏结束 !!!!!!");

        // 停止游戏循环
        if (rpsGameManager != null)
            rpsGameManager.gameObject.SetActive(false);
        if (actionManager != null)
            actionManager.gameObject.SetActive(false);

        // 激活UI
        if (resultPanel == null || resultFeedbackText == null)
        {
            Debug.LogError("ResultPanel 或 resultFeedbackText 未在 Inspector 中设置！");
            return;
        }

        resultPanel.SetActive(true);

        // 根据结果显示文本
        switch (result)
        {
            case GameResult.Win:
                resultFeedbackText.text = "恭喜！你获得了胜利！";
                break;
            case GameResult.Lose:
                resultFeedbackText.text = "很遗憾，你失败了。";
                break;
            case GameResult.Draw:
                resultFeedbackText.text = "平局！"; 
                break;
        }
    }
    /// <summary>
    /// (已修正) 在 P4 (索引 4) 位置召唤或复活一个单位。
    /// 此版本通过 "销毁并重建" 来确保 100% 刷新为 CharacterData 的初始状态。
    /// </summary>
    /// <param name="data">要召唤的角色数据 (包含所有基础数值)</param>
    /// <param name="team">召唤物所属队伍</param>
    public void SpawnP4Summon(CharacterData data, int team)
    {
        PlayerCharacter p4 = players[4];

        // --- 1. 检查是否需要销毁旧实例 ---
        if (p4 != null)
        {
            // (如果 p4 存活，则跳过)
            if (p4.currentHealth > 0)
            {
                Debug.LogWarning("[BattleManager] P4 (帕皮特) 已经存活，跳过召唤。");
                return;
            }

            // (如果 p4 死亡，则销毁旧的 GameObject 以便重建)
            Debug.Log($"[BattleManager] P4 (帕皮特) 正在被销毁并重新召唤...");

            Destroy(p4.gameObject);
            players[4] = null; // 清除引用
        }

        // --- 2. (重新)创建实例 ---
        // (p4 现在必定是 null)

        Debug.Log("[BattleManager] 召唤 P4 (帕皮特)...");

        InitializePlayer(4, basePlayerPrefab, data, team, playerHealthTexts[4], playerStatusTexts[4], playerPortraitImages[4]);

        // --- 3. 显示UI ---
        if (p4_UIParent != null)
        {
            p4_UIParent.SetActive(true);
        }
    }

    /// <summary>
    /// 由 'ReStartButton' 调用
    /// </summary>
    public void OnRestartClick()
    {
        Debug.Log("加载场景: " + characterSelectionSceneName);
        SceneManager.LoadScene(characterSelectionSceneName);
    }

    /// <summary>
    /// 由 'BackButton' 调用
    /// </summary>
    public void OnBackClick()
    {
        Debug.Log("加载场景: " + menuSceneName);
        SceneManager.LoadScene(menuSceneName);
    }
}