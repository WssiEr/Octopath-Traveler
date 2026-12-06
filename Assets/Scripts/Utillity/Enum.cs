/*
 * 文件名：Enum.cs
 * 业务说明：集中声明项目中使用的枚举类型。
 */

public enum GameMode
{
    InteractionMenu, // InteractionMenu 枚举值
    Explore, // Explore 枚举值
    Battle, // Battle 枚举值
    Pause // Pause 枚举值
}

public enum ActiveMap
{
    Player, // Player 枚举值
    UI, // UI 枚举值
    Battle, // Battle 枚举值
    None // None 枚举值
}

public enum CameraView
{
    Explore, // Explore 枚举值
    Battle, // Battle 枚举值
    BattleResult // BattleResult 枚举值
}

public enum PlayerJob
{
    Any, // Any 枚举值
    Warrior, // Warrior 枚举值
    Apothecary, // Apothecary 枚举值
    Cleric, // Cleric 枚举值
    Dancer, // Dancer 枚举值
    Hunter, // Hunter 枚举值
    Merchant, // Merchant 枚举值
    Scholar, // Scholar 枚举值
    Thief // Thief 枚举值
}

public enum GrowthRank
{
    S,
    A,
    B,
    C,
    D
}

public enum ItemType
{
    Equipment = 0, // Equipment 枚举值
    Consumable = 1, // Consumable 枚举值
}

public enum ItemIconKey
{
    Weapon, // Weapon 枚举值
    Armor, // Armor 枚举值
    Accessory, // Accessory 枚举值
    Healing, // Healing 枚举值
    SP, // SP 枚举值
    Revive, // Revive 枚举值
    Cure, // Cure 枚举值
    KeyItem, // KeyItem 枚举值
}

public enum PanelType
{
    Item,
    Buy,
    Sell,
    Equipment
}

public enum EquipmentCategory
{
    Weapon,
    Shield,
    Head,
    Body,
    Accessory,
}

public enum EquipSlot
{
    Sword,
    Spear,
    Dagger,
    Axe,
    Bow,
    Staff,
    Shield,
    Head,
    Body,
    Accessory1,
    Accessory2,
}

public enum WeaponType
{
    None = 0,
    Sword,
    Spear,
    Dagger,
    Axe,
    Bow,
    Staff,
}

public enum StatType
{
    MaxHP = 0,
    MaxMP = 1,
    PAtk = 2,
    PDef = 3,
    MAtk = 4,
    MDef = 5,
    Speed = 6,
    Accuracy = 7,
    Evasion = 8,

    CurrentHP = 100,
    CurrentMP = 101,
    CurrentBP = 102
}

public enum EnemyLayoutFormation
{
    line = 0,
    BossTriangle = 1
}

public enum FadeStyle
{
    PanelFade,
    WipeMask
}

public enum BattleCommandType
{
    Attack,
    Skill,
    Defend,
    Item,
    Escape
}

public enum TargetType
{
    SingleEnemy,
    AllEnemies,
    SingleAlly,
    AllAllies,
    Self
}