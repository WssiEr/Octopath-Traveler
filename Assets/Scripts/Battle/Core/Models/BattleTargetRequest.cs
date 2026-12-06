using UnityEngine;

public struct BattleTargetRequest
{
    public string TargetEntityID;

    public TargetType Type;

    public bool HasTargetEntity => !string.IsNullOrEmpty(TargetEntityID);

    #region 构造请求

    public static BattleTargetRequest FromType(TargetType type) => new BattleTargetRequest { Type = type };

    public static BattleTargetRequest SingleEnemy(string id)
    {
        return new BattleTargetRequest { Type = TargetType.SingleEnemy, TargetEntityID = id };
    }

    public static BattleTargetRequest SingleAlly(string id)
    {
        return new BattleTargetRequest { Type = TargetType.SingleAlly, TargetEntityID = id };
    }

    #endregion

    public static BattleTargetRequest Self(string id)
    {
        return new BattleTargetRequest { Type = TargetType.Self, TargetEntityID = id };
    }
}