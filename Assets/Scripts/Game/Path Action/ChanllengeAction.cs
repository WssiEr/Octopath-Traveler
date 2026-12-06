using SFrameWork.Event;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class ChanllengeAction : ActionBase
{
    [Header("Chanllenge Action")] public AssetReference BattleSceneReference; //关卡场景引用
    public List<CharacterDefinitionSO> npcTeamMembers;

    [Header("阵型")] public EnemyLayoutFormation enemyLayoutFormation = EnemyLayoutFormation.line;
    public CharacterDefinitionSO CurrentCharacter { get; private set; }
    public int Difficulty { get; private set; }

    private void Awake()
    {
        CurrentCharacter = GetComponent<CharacterIdentity>().CharacterDefinition;


        npcTeamMembers ??= new();
        if (!npcTeamMembers.Contains(CurrentCharacter))
            npcTeamMembers.Insert(0, CurrentCharacter);
    }

    public override void TriggerAction(AllyDefinitionSO interactor)
    {
        Difficulty = EvaluateDiffculty(EvaluatePlayerTeamPower(), EvaluateEnemyTeamPower());
        EventBus.Publish(new PanelRequestEvent(this));
    }

    private int EvaluatePlayerTeamPower()
    {
        var partyMembers = PartyManager.Instance.PartyMembers;
        var totalPower = 0;
        foreach (var member in partyMembers)
        {
            totalPower += CharacterRuntimeData.EvaluatePowerFromStats(member.GetTotalStats());
        }

        return totalPower;
    }

    public override void Execute()
    {
        BattleService.Instance.StartBattleFromAction(this);
    }

    #region 战斗力相关

    private int EvaluateEnemyTeamPower()
    {
        var totalPower = 0;
        foreach (var enemy in npcTeamMembers)
        {
            totalPower += CharacterRuntimeData.EvaluatePowerFromStats(enemy.BaseStats);
        }

        return totalPower;
    }

    private int EvaluateDiffculty(int playerPower, int enemyPower)
    {
        float difficulty = (float)enemyPower / playerPower;
        if (difficulty < 0.2f) return 1;
        if (difficulty < 0.3f) return 2;
        //一直到10级
        if (difficulty < 0.4f) return 3;
        if (difficulty < 0.5f) return 4;
        if (difficulty < 0.6f) return 5;
        if (difficulty < 0.7f) return 6;
        if (difficulty < 0.8f) return 7;
        if (difficulty < 0.9f) return 8;
        if (difficulty < 1.0f) return 9;
        return 10;
    }

    #endregion
}