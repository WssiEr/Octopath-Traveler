using Battle.Runtime.Service;
using UnityEngine;

public class BattleFieldManager : MonoBehaviour
{
    [Header("Prefab")] [SerializeField] private BattleUnit battleUnitPrefab;
    [SerializeField] private BattleFieldLayout battleFieldLayout;

    private Transform allyRoot;
    private Transform enemyRoot;
    private readonly Dictionary<BattleUnit, Vector3> _homePos = new();

    private readonly List<BattleUnit> _spawnedAllyUnits = new();
    private readonly List<BattleUnit> _spawnedEnemyUnits = new();

    public IReadOnlyList<BattleUnit> SpawnedAllyUnits => _spawnedAllyUnits;
    public IReadOnlyList<BattleUnit> SpawnedEnemyUnits => _spawnedEnemyUnits;

    private EnemyLayoutFormation _currentFormation = EnemyLayoutFormation.line; //TODO:之后做成动态的

    public void SpawnAll(BattleStartPayload payload)
    {
        battleFieldLayout = FindAnyObjectByType<BattleFieldLayout>();

        allyRoot = new GameObject("AllyRoot").transform;
        allyRoot.SetParent(battleFieldLayout.transform, false);
        enemyRoot = new GameObject("EnemyRoot").transform;
        enemyRoot.SetParent(battleFieldLayout.transform, false);

        _currentFormation = payload.Formation;

        ClearAllUnits();

        _spawnedAllyUnits.AddRange(SpawnSide(payload.Allies.Count, true));
        _spawnedEnemyUnits.AddRange(SpawnSide(payload.Enemies.Count, false));
    }

    /// <summary>
    /// 根据数量和阵营，生成对应数量的单位
    /// </summary>
    private List<BattleUnit> SpawnSide(int count, bool isAlly)
    {
        List<BattleUnit> units = new();
        for (int i = 0; i < count; i++)
        {
            Vector3 targetSlotPos = isAlly
                ? battleFieldLayout.GetAllySlotPos(i, count)
                : battleFieldLayout.GetEnemySlotPos(i, count, _currentFormation);
            Vector3 spawnPos = isAlly ? battleFieldLayout.initTrans.position : targetSlotPos;

            // 生成单位
            BattleUnit unitObj = Instantiate(battleUnitPrefab, spawnPos, Quaternion.identity,
                isAlly ? allyRoot : enemyRoot);

            units.Add(unitObj); //记录缓存
            _homePos[unitObj] = targetSlotPos;
        }

        return units;
    }

    /// <summary>
    /// 清空所有单位
    /// </summary>
    private void ClearAllUnits()
    {
        foreach (var unit in _spawnedAllyUnits)
        {
            Destroy(unit.gameObject);
        }

        foreach (var unit in _spawnedEnemyUnits)
        {
            Destroy(unit.gameObject);
        }

        _spawnedEnemyUnits.Clear();
        //_spawnedAllyUnits.Clear();
        _homePos.Clear();
    }

    public Vector3 GetHomePos(BattleUnit unit) => _homePos[unit];
    public Vector3 GetActionPos() => battleFieldLayout.playerTrans.position;
}