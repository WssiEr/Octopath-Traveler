/*
 * 文件名：PartyManager.cs
 * 业务说明：管理 PartyManager 对应模块的核心业务流程。
 */

using SFrameWork.Event;
using UnityEngine;

[RequireComponent(typeof(PartyFieldController))]
public class PartyManager : Singleton<PartyManager>, IEventReceiver<GameModeChangeEvent>
{
    private PartyFieldController fieldController;

    [Header("Inital Party")] [SerializeField]
    private CharacterDefinitionSO PlayerDefinition;

    [SerializeField] private List<CharacterRuntimeData> partyMembers = new();
    public List<CharacterRuntimeData> PartyMembers => partyMembers;

    private bool IsPlayerHidden;

    /// <summary>
    /// 初始化组件引用和运行时数据。
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        InitParty();
        fieldController = GetComponent<PartyFieldController>();
    }

    void Start()
    {
        ApplyInitalEquipment();
    }

    private void OnEnable() => EventBus.Subscribe(this);
    private void OnDisable() => EventBus.Unsubscribe(this);

    /// <summary>
    /// 初始化队伍成员。
    /// </summary>
    private void InitParty()
    {
        if (partyMembers.Count == 0)
            partyMembers.Add(new CharacterRuntimeData(PlayerDefinition));
    }

    /// <summary>
    /// 向队伍添加角色成员。
    /// </summary>
    /// <param name="characterDefinition">角色定义</param>
    private void AddMember(CharacterDefinitionSO characterDefinition)
    {
        partyMembers.Add(new CharacterRuntimeData(characterDefinition));
        RefreshFieldFollowers();
    }

    /// <summary>
    /// 招募新角色加入队伍。
    /// </summary>
    /// <param name="newCharacter">新角色数据</param>
    public void RecruitMember(CharacterDefinitionSO newCharacter)
    {
        FadeController.Instance.SetStyle(FadeStyle.WipeMask);
        FadeController.Instance.FadeOut(() =>
        {
            AddMember(newCharacter);
            FadeController.Instance.FadeIn(() => GameModeManager.Instance.RequestChangeMode(GameMode.Explore));
        });
    }

    /// <summary>
    /// 刷新场景中的队伍跟随者。
    /// </summary>
    private void RefreshFieldFollowers()
    {
        List<CharacterDefinitionSO> defs = new(partyMembers.Count);
        foreach (var member in partyMembers)
            defs.Add(member.Definition);

        fieldController.UpdateFollowers(defs);
    }

    public void ApplyInitalEquipment()
    {
        foreach (var member in partyMembers)
            member.ApplyInitialEquipment();
    }

    public void OnEvent(GameModeChangeEvent evt)
    {
        if (evt.newMode == GameMode.Battle)
        {
            if (IsPlayerHidden)
                return;
            IsPlayerHidden = true;
            fieldController.SetPlayerActive(false);
            fieldController.ClearFollowers();
            return;
        }

        if (evt.newMode == GameMode.Explore)
        {
            if (!IsPlayerHidden)
                return;
            IsPlayerHidden = false;
            fieldController.SetPlayerActive(true);
            RefreshFieldFollowers();
        }
    }
}