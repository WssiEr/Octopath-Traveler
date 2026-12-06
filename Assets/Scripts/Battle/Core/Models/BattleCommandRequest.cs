namespace Battle.Core.Models;

/// <summary>
/// 一次性的请求，用于发送战斗时的命令
/// </summary>
public class BattleCommandRequest
{
    public BattleCommandType CommandType;
    public BattleTargetRequest Target;

    public static BattleCommandRequest CreateAttack(BattleTargetRequest target)
    {
        return new BattleCommandRequest
        {
            CommandType = BattleCommandType.Attack,
            Target = target
        };
    }

    public static BattleCommandRequest CreateDefend()
    {
        return new BattleCommandRequest { CommandType = BattleCommandType.Defend };
    }
}