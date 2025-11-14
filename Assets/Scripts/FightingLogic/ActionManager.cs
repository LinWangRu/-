using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;



public class ActionManager : MonoBehaviour
{
    [Header("核心引用")]
    [SerializeField]
    public BattleManager battleManager;

    [Header("行动阶段UI (P0)")]
    [SerializeField]
    private GameObject actionPanel;
    [SerializeField]
    private TextMeshProUGUI timerText;
    [SerializeField]
    private Button attackButton;
    [SerializeField]
    private Button healButton;
    [SerializeField]
    private Button specialButton;
    [SerializeField]
    private Image specialButtonImage;
    [SerializeField]
    private TextMeshProUGUI specialButtonText; // specialButton 上的 TextMeshPro

    [Header("目标选择UI (P0)")]
    [SerializeField]
    private Button[] targetButtons = new Button[4];

    [Header("中断/确认UI")]
    [SerializeField]
    private GameObject confirmPanel;
    [SerializeField]
    private TextMeshProUGUI confirmText;
    [SerializeField]
    private Button confirmYesButton;
    [SerializeField]
    private Button confirmNoButton;

    [Header("技能选择UI (沃夫)")]
    [SerializeField]
    private GameObject skillChoicePanel;
    [SerializeField]
    private Button[] skillChoiceButtons = new Button[3];
    [SerializeField]
    private TextMeshProUGUI[] skillChoiceTexts = new TextMeshProUGUI[3];


    [Header("行动设置")]
    [SerializeField]
    private float actionTime = 8.0f;
    [SerializeField]
    private float aiThinkTime = 1.0f;

    // --- 内部状态 ---
    private PlayerCharacter currentActor;
    private bool isActionTaken;

    private bool isWaitingForConfirm = false;
    private bool confirmResult_internal = false;

    private bool isInterruptTargeting = false;
    private PlayerCharacter interruptTarget_internal = null;

    private bool isWaitingForSkillChoice = false;
    private SkillData skillChoiceResult_internal = null;


    /// <summary>
    /// 检查 ActionManager 是否正忙于等待玩家输入 (例如【血脉】或【隐匿】)
    /// </summary>
    public bool IsWaitingForChoice
    {
        get
        {
            // 检查是否在等待“确认”或“技能选择”
            return isWaitingForConfirm || isWaitingForSkillChoice;
        }
    }


    void Start()
    {
        attackButton.onClick.AddListener(OnClick_Attack);
        healButton.onClick.AddListener(OnClick_Heal);

        if (specialButton) specialButton.onClick.AddListener(OnClick_Special);

        for (int i = 0; i < targetButtons.Length; i++)
        {
            int index = i;
            targetButtons[i].onClick.AddListener(() => OnClick_Target(index));
            if (index != 0)
            {
                CharacterTooltipTrigger trigger = targetButtons[i].gameObject.GetComponent<CharacterTooltipTrigger>();
                if (trigger == null)
                {
                    trigger = targetButtons[i].gameObject.AddComponent<CharacterTooltipTrigger>();
                }
                trigger.playerIndex = index;
            }
        }

        confirmYesButton.onClick.AddListener(OnClick_ConfirmYes);
        confirmNoButton.onClick.AddListener(OnClick_ConfirmNo);

        for (int i = 0; i < skillChoiceButtons.Length; i++)
        {
            int index = i;
            // 我们在 RequestSkillChoice 中动态设置点击事件
        }

        confirmPanel.SetActive(false);
        actionPanel.SetActive(false);
        skillChoicePanel.SetActive(false);
        HideTargetButtons();
    }

    public void StartActionPhase(PlayerCharacter actor)
    {
        currentActor = actor;
        isActionTaken = false;
        actionPanel.SetActive(true);
        timerText.text = actionTime.ToString("F1");

        if (actor.playerIndex == 0)
        {
            StartCoroutine(RunHumanTurn(actor));
        }
        else
        {
            StartCoroutine(RunAITurn(actor));
        }
    }

    // --- 1. 真人玩家 (P0) 逻辑 ---

    private IEnumerator RunHumanTurn(PlayerCharacter actor)
    {
        ShowActionButtons(actor);
        HideTargetButtons();

        float timer = actionTime;
        while (timer > 0)
        {
            if (isActionTaken) yield break;
            timer -= Time.deltaTime;
            timerText.text = timer.ToString("F1");
            yield return null;
        }

        if (!isActionTaken)
        {
            Debug.Log($"[ActionManager] {actor.name} 行动超时，视为弃权。");
            isActionTaken = true;
            EndTurn();
        }
    }

    // P0: 点击 "攻击"
    public void OnClick_Attack()
    {
        if (isActionTaken) return;
        StartCoroutine(HandleActionChoice(ActionType.Attack, currentActor));
    }

    // P0: 点击 "治疗" 
    public void OnClick_Heal()
    {
        if (isActionTaken) return;
        StartCoroutine(HandleActionChoice(ActionType.Heal, currentActor));
    }

    // P0: 点击 "特殊"
    public void OnClick_Special()
    {
        if (isActionTaken) return;
        StartCoroutine(HandleActionChoice(ActionType.Special, currentActor));
    }


    // P0: 点击一个目标
    public void OnClick_Target(int targetIndex)
    {
        if (isActionTaken && !isInterruptTargeting) return;

        PlayerCharacter target = battleManager.players[targetIndex];

        if (isInterruptTargeting)
        {
            Debug.Log($"[中断] 选择了目标: {target.name}");
            interruptTarget_internal = target;
            isInterruptTargeting = false;
            HideTargetButtons();
        }
        else
        {
            isActionTaken = true;
            StartCoroutine(ProcessAttackCoroutine(currentActor, target));
        }
    }

    private IEnumerator ProcessAttackCoroutine(PlayerCharacter attacker, PlayerCharacter target)
    {
        yield return battleManager.ProcessAttack(attacker, target);
        EndTurn();
    }


    // --- 2. AI 玩家逻辑  ---

    private IEnumerator RunAITurn(PlayerCharacter actor)
    {
        HideActionButtons();
        HideTargetButtons();
        timerText.text = "AI...";

        yield return new WaitForSeconds(aiThinkTime);

        List<ActionType> availableActions = new List<ActionType>(actor.currentAvailableActions);
        if (availableActions.Count == 0)
        {
            Debug.Log($"[ActionManager] {actor.name} (AI) 没有可用行动，弃权。");
            EndTurn();
            yield break;
        }

        // (*** TODO: AI 也需要处理 ActionType.Special ***)
        availableActions.Remove(ActionType.Special);
        //availableActions.Remove(ActionType.Defend);

        if (actor.IsAtFullHealth)
        {
            availableActions.Remove(ActionType.Heal);
        }
        ActionType chosenAction = ActionType.Special;
        if (availableActions.Count > 0)
        {
            chosenAction = availableActions[Random.Range(0, availableActions.Count)];
        }

        yield return StartCoroutine(HandleActionChoice(chosenAction, actor));

        EndTurn();
    }

    // (*** 通用行动处理协程 (P0 和 AI 均可调用) ***)
    private IEnumerator HandleActionChoice(ActionType action, PlayerCharacter actor)
    {
        if (isActionTaken && actor.playerIndex == 0) { yield break; }

        if (actor.playerIndex == 0)
        {
            // (*** 修改 ***)
            // 只有在P0点击了“非攻击”按钮时，才立即锁定行动
            if (action == ActionType.Heal || action == ActionType.Special)
            {
                isActionTaken = true;
            }
            HideActionButtons();
        }

        bool wasHandledBySkill = false;

        yield return actor.Broadcast_OnActionChoice(action, this, (handled) => {
            wasHandledBySkill = handled;
        });

        if (!wasHandledBySkill)
        {
            // (*** 标准流程 ***)
            if (actor.playerIndex == 0)
            {
                if (action == ActionType.Heal)
                {
                    Debug.Log($"[ActionManager] 技能未处理，P0 执行标准治疗。");
                    battleManager.ProcessHeal_Standard(actor, actor);
                }
                else if (action == ActionType.Attack)
                {
                    Debug.Log($"[ActionManager] 技能未处理，P0 显示目标按钮。");
                    ShowTargetButtons(actor);
                }
                // (*** 注意: "Special" 必须被技能处理，否则 P0 点击无效 ***)
            }
            else
            {
                // (*** AI 逻辑 ***)
                if (action == ActionType.Heal)
                {
                    Debug.Log($"[ActionManager] 技能未处理，AI 执行标准治疗。");
                    battleManager.ProcessHeal_Standard(actor, actor);
                }
                else if (action == ActionType.Attack)
                {
                    Debug.Log($"[ActionManager] 技能未处理，AI 执行标准攻击。");
                    bool success = false;
                    yield return StartCoroutine(TryAI_Attack(actor, (s) => { success = s; }));
                    if (!success)
                    {
                        Debug.Log($"[ActionManager] {actor.name} (AI) 尝试 {action} 失败。");
                    }
                }
            }
        }
        // 确保“特殊”行动(如果被技能处理了)也能正确结束回合
        if (actor.playerIndex == 0 && (action == ActionType.Heal || (action == ActionType.Special && wasHandledBySkill)))
        {
            EndTurn();
        }
    }


    // AI 攻击逻辑 (协程)
    private IEnumerator TryAI_Attack(PlayerCharacter aiActor, System.Action<bool> callback)
    {
        List<PlayerCharacter> validTargets = new List<PlayerCharacter>();
        Taunt_Buff tauntBuff = aiActor.BuffManager.GetBuff<Taunt_Buff>();
        if (tauntBuff != null && tauntBuff.Caster != null && tauntBuff.Caster.currentHealth > 0)
        {
            Debug.Log($"[ActionManager] AI {aiActor.name} 处于【嘲讽】状态，强制攻击 {tauntBuff.Caster.name}");
            validTargets.Add(tauntBuff.Caster); // 唯一合法目标
        }
        else
        {
            // 计算 AI 的 "有效" 攻击距离
            int effectiveRange = aiActor.currentAttackRange + aiActor.GetTotalAttackRangeBonus();

            for (int i = 0; i < battleManager.players.Length; i++)
            {
                PlayerCharacter target = battleManager.players[i];
                if (target.teamIndex == aiActor.teamIndex) continue;
                if (target.currentHealth <= 0) continue;

                int distance = battleManager.GetDynamicDistance(aiActor, target);

                // (*** 核心修改 ***)
                // 使用 "有效" 距离进行比较
                if (distance <= effectiveRange)
                {
                    validTargets.Add(target);
                }
            }

            if (validTargets.Count > 0)
            {
                PlayerCharacter finalTarget = validTargets[Random.Range(0, validTargets.Count)];
                Debug.Log($"[ActionManager] {aiActor.name} (AI) 决定攻击 {finalTarget.name} (距离: {battleManager.GetDynamicDistance(aiActor, finalTarget)}, 有效: {effectiveRange})");

                yield return battleManager.ProcessAttack(aiActor, finalTarget);
                callback(true);
            }
            else
            {
                callback(false);
            }
        }
    }

    // --- 3. 辅助和收尾方法 ---
    private void EndTurn()
    {
        actionPanel.SetActive(false);
        HideActionButtons();
        HideTargetButtons();
        battleManager.EndActionPhase();
    }

    private void ShowActionButtons(PlayerCharacter actor)
    {
        attackButton.gameObject.SetActive(actor.currentAvailableActions.Contains(ActionType.Attack)); 
        bool canHeal = actor.currentAvailableActions.Contains(ActionType.Heal) && !actor.IsAtFullHealth;
        healButton.gameObject.SetActive(canHeal);

        SpecialActionUIInfo specialActionInfo = actor.GetSpecialActionUIInfo(); 

        if (specialButton != null && specialActionInfo.IsValid) 
        {
            specialButton.gameObject.SetActive(true);
            if (specialButtonText) specialButtonText.text = specialActionInfo.ActionName;

            // (*** 新增逻辑：加载和设置图片 ***)
            if (specialButtonImage != null && !string.IsNullOrEmpty(specialActionInfo.ImageName))
            {
                // 路径 "Image/Button/" + "冲锋"
                string imagePath = $"Image/Button/{specialActionInfo.ImageName}";
                Sprite sprite = Resources.Load<Sprite>(imagePath);

                if (sprite != null)
                {
                    specialButtonImage.sprite = sprite;
                    specialButtonImage.enabled = true;
                }
                else
                {
                    Debug.LogWarning($"[ActionManager] 未能在 Resources/{imagePath} 找到图片");
                    specialButtonImage.enabled = false;
                }
            }
            else if (specialButtonImage != null)
            {
                // 没有配置图片名称，则禁用 Image 组件
                specialButtonImage.enabled = false;
            }
        }
        else if (specialButton != null)
        {
            specialButton.gameObject.SetActive(false);
        }
    }

    private void HideActionButtons()
    {
        attackButton.gameObject.SetActive(false);
        healButton.gameObject.SetActive(false);
        if (specialButton != null) specialButton.gameObject.SetActive(false); //

        // (*** 新增逻辑：隐藏图片 ***)
        if (specialButtonImage != null)
        {
            specialButtonImage.enabled = false;
        }
    }

    private void ShowTargetButtons(PlayerCharacter attacker)
    {
        Taunt_Buff tauntBuff = attacker.BuffManager.GetBuff<Taunt_Buff>();
        if (tauntBuff != null && tauntBuff.Caster != null && tauntBuff.Caster.currentHealth > 0)
        {
            Debug.Log($"[ActionManager] {attacker.name} 处于【嘲讽】状态，只能攻击 {tauntBuff.Caster.name}");

            // 强制索敌
            for (int i = 0; i < targetButtons.Length; i++)
            {
                Button button = targetButtons[i];
                // 只有 "施法者" 按钮(i) 是可交互的
                bool isCaster = (i == tauntBuff.Caster.playerIndex);
                button.gameObject.SetActive(true);
                button.interactable = isCaster;
            }
            return; // (重要) 跳过后续的常规索敌
        }
        int effectiveRange = attacker.currentAttackRange + attacker.GetTotalAttackRangeBonus();
        Debug.Log($"[ShowTargetButtons] {attacker.name} 基础距离: {attacker.currentAttackRange}, 额外: {attacker.GetTotalAttackRangeBonus()}, 总计: {effectiveRange}");

        for (int i = 0; i < targetButtons.Length; i++)
        {
            PlayerCharacter target = battleManager.players[i];
            Button button = targetButtons[i];

            if (target == null || target.currentHealth <= 0)
            {
                button.gameObject.SetActive(true);
                button.interactable = false;
                continue;
            }

            if (target.teamIndex == attacker.teamIndex)
            {
                button.gameObject.SetActive(true);
                button.interactable = false;
                continue;
            }

            int distance = battleManager.GetDynamicDistance(attacker, target);

            // (*** 核心修改 ***)
            // 使用 "有效" 距离进行比较
            bool inRange = distance <= effectiveRange;

            button.gameObject.SetActive(true);
            button.interactable = inRange;
        }
    }

    private void HideTargetButtons()
    {
        foreach (Button button in targetButtons)
        {
            if (button != null)
            {
                button.gameObject.SetActive(true);
                button.interactable = false;
            }
        }
    }

    // --- 4. 中断/确认/目标选择 协程 ---

    public IEnumerator RequestConfirm(string queryText, System.Action<bool> resultCallback)
    {
        isWaitingForConfirm = true;
        confirmResult_internal = false;
        confirmPanel.SetActive(true);
        confirmText.text = queryText;

        while (isWaitingForConfirm)
        {
            yield return null;
        }

        confirmPanel.SetActive(false);
        resultCallback(confirmResult_internal);
    }
    public IEnumerator RequestTarget(PlayerCharacter actor, System.Action<PlayerCharacter> targetCallback)
    {
        interruptTarget_internal = null;
        isInterruptTargeting = true;
        actionPanel.SetActive(false);
        confirmPanel.SetActive(false);
        ShowTargetButtons(actor);
        if (actor.statusTextUI != null)
            actor.statusTextUI.text = "请选择目标";

        while (isInterruptTargeting)
        {
            yield return null;
        }

        HideTargetButtons();
        if (actor.statusTextUI != null)
            actor.statusTextUI.text = "";

        targetCallback(interruptTarget_internal);
    }
    public void OnClick_ConfirmYes()
    {
        if (!isWaitingForConfirm) return;
        confirmResult_internal = true;
        isWaitingForConfirm = false;
    }
    public void OnClick_ConfirmNo()
    {
        if (!isWaitingForConfirm) return;
        confirmResult_internal = false;
        isWaitingForConfirm = false;
    }

    public IEnumerator RequestSkillChoice(List<SkillData> choices, System.Action<SkillData> callback)
    {
        isWaitingForSkillChoice = true;
        skillChoiceResult_internal = null;
        skillChoicePanel.SetActive(true);

        for (int i = 0; i < skillChoiceButtons.Length; i++)
        {
            if (i < choices.Count)
            {
                SkillData data = choices[i];
                skillChoiceButtons[i].gameObject.SetActive(true);
                skillChoiceTexts[i].text = data.skillName;

                skillChoiceButtons[i].onClick.RemoveAllListeners();
                skillChoiceButtons[i].onClick.AddListener(() => OnClick_SkillChoice(data));
            }
            else
            {
                skillChoiceButtons[i].gameObject.SetActive(false);
            }
        }

        while (isWaitingForSkillChoice)
        {
            yield return null;
        }

        skillChoicePanel.SetActive(false);
        callback(skillChoiceResult_internal);
    }

    private void OnClick_SkillChoice(SkillData data)
    {
        if (!isWaitingForSkillChoice) return;
        skillChoiceResult_internal = data;
        isWaitingForSkillChoice = false;
    }

    // (*** ↓↓↓ 在 ActionManager.cs 中替换此方法 ↓↓↓ ***)

    /// <summary>
    /// (已修正) 请求玩家确认，但带有计时器。
    /// </summary>
    public IEnumerator RequestConfirmWithTimer(
        string queryText,
        float time,
        bool timeoutResult,
        TextMeshProUGUI statusTextToClear,
        System.Action<bool> resultCallback)
    {
        // 1. 准备UI
        isWaitingForConfirm = true;
        confirmResult_internal = timeoutResult;
        confirmPanel.SetActive(true);
        confirmText.text = queryText; // 提示文本显示在"确认面板"上

        // (*** 错误已修正：不再在这里清空状态栏 ***)
        // if (statusTextToClear != null)
        // {
        //     statusTextToClear.text = ""; // (旧的错误代码)
        // }

        // 2. 倒计时
        float timer = time;
        while (timer > 0 && isWaitingForConfirm)
        {
            if (timerText != null)
            {
                timerText.text = timer.ToString("F1");
            }
            timer -= Time.deltaTime;
            yield return null;
        }

        // 3. 结束
        if (timerText != null)
        {
            timerText.text = ""; // 清空计时器
        }

        // (*** 核心修正：现在，在操作结束后，清空状态栏 ***)
        if (statusTextToClear != null)
        {
            statusTextToClear.text = "";
        }

        isWaitingForConfirm = false;
        confirmPanel.SetActive(false);
        resultCallback(confirmResult_internal); // 返回最终结果
    }


    /// <summary>
    /// (已修正) 请求玩家选择目标，但带有计时器。
    /// </summary>
    public IEnumerator RequestTargetWithTimer(
        PlayerCharacter actor,
        float time,
        TextMeshProUGUI statusTextToClear,
        System.Action<PlayerCharacter> targetCallback)
    {
        // 1. 准备UI
        interruptTarget_internal = null;
        isInterruptTargeting = true;
        actionPanel.SetActive(false);
        confirmPanel.SetActive(false);
        ShowTargetButtons(actor);

        if (timerText != null)
        {
            timerText.text = "请选择目标";
        }


        // 2. 倒计时
        float timer = time;
        while (timer > 0 && isInterruptTargeting)
        {
            if (timerText != null)
            {
                // (显示倒计时，覆盖“请选择目标”)
                timerText.text = timer.ToString("F1");
            }
            timer -= Time.deltaTime;
            yield return null;
        }

        // 3. 结束
        if (timerText != null)
        {
            timerText.text = ""; // 清空计时器
        }

        // 4. 检查是否超时 (逻辑不变)
        if (isInterruptTargeting)
        {
            Debug.LogWarning($"[ActionManager] {actor.name} 选择目标超时！");
            isInterruptTargeting = false;

            // (执行超时逻辑：随机选择一个合法目标)
            List<PlayerCharacter> validTargets = new List<PlayerCharacter>();
            int effectiveRange = actor.currentAttackRange + actor.GetTotalAttackRangeBonus();

            for (int i = 0; i < battleManager.players.Length; i++)
            {
                PlayerCharacter target = battleManager.players[i];
                if (target == null || target.currentHealth <= 0 || target.teamIndex == actor.teamIndex)
                {
                    continue;
                }
                int distance = battleManager.GetDynamicDistance(actor, target);
                if (distance <= effectiveRange)
                {
                    validTargets.Add(target);
                }
            }

            if (validTargets.Count > 0)
            {
                interruptTarget_internal = validTargets[Random.Range(0, validTargets.Count)];
                Debug.Log($"[ActionManager] 系统已随机选择: {interruptTarget_internal.name}");
            }
            else
            {
                Debug.LogError($"[ActionManager] 随机失败：{actor.name} 没有任何合法目标！");
                interruptTarget_internal = null;
            }
        }

        // 5. 清理并返回
        HideTargetButtons();

        // (*** 核心修正：现在，在操作结束后，清空状态栏 ***)
        if (statusTextToClear != null)
        {
            statusTextToClear.text = "";
        }

        targetCallback(interruptTarget_internal);
    }
    /// <summary>
    /// (*** 新增方法：供【讥笑】调用 ***)
    /// 请求玩家从一个 "预先筛选" 好的目标列表 中选择
    /// </summary>
    public IEnumerator RequestTargetFromList(
        List<PlayerCharacter> validTargets,
        string prompt,
        float time,
        System.Action<PlayerCharacter> targetCallback)
    {
        interruptTarget_internal = null;
        isInterruptTargeting = true;
        actionPanel.SetActive(false);
        confirmPanel.SetActive(false);

        // --- 核心逻辑 ---
        HideTargetButtons(); // 1. 先隐藏所有按钮

        for (int i = 0; i < targetButtons.Length; i++)
        {
            Button button = targetButtons[i];
            PlayerCharacter pc = battleManager.players[i];

            // 2. 检查这个按钮(i)是否在 "有效列表" 中
            if (pc != null && validTargets.Contains(pc))
            {
                button.gameObject.SetActive(true);
                button.interactable = true;
            }
            else
            {
                // (保持按钮不可交互，但可见，以维持布局)
                button.gameObject.SetActive(true);
                button.interactable = false;
            }
        }
        // --- 核心逻辑结束 ---

        if (timerText != null) timerText.text = prompt;

        float timer = time;
        while (timer > 0 && isInterruptTargeting)
        {
            if (timerText != null) timerText.text = timer.ToString("F1");
            timer -= Time.unscaledDeltaTime; // (使用 unscaledDeltaTime)
            yield return null;
        }

        if (timerText != null) timerText.text = "";

        if (isInterruptTargeting) // (超时)
        {
            isInterruptTargeting = false;
            // (超时随机)
            interruptTarget_internal = validTargets[Random.Range(0, validTargets.Count)];
            Debug.Log($"[ActionManager] 【讥笑】选择目标超时，随机选择: {interruptTarget_internal.name}");
        }

        HideTargetButtons(); // 清理
        targetCallback(interruptTarget_internal);
    }
}