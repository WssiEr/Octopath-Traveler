using System.Collections;
using Battle.Core.FSM;
using UnityEngine;

public class TargetSelectionState : BattleState
{
    public TargetSelectionState(BattleController battleController) : base(battleController)
    {
    }

    private List<BattleEntity> _targets;
    private int _currentIndex;

    // 用于标记当前帧是否忽略确认操作
    private bool _ignoreConfirmThisFrame;

    // 导航输入的冷却时间，防止连续触发移动逻辑
    private float _navigateCooldown;

    // 输入冷却时间的常量值
    private const float InputCooldownTime = 0.15f;

    public override IEnumerator Enter()
    {
        _targets = BattleTargeting.CollectTargets(_battleController.CurrentEntity,
            _battleController.CurrentCommand.Target.Type, _battleController.AllEntities);
        _currentIndex = 0;
        _navigateCooldown = 0;
        _ignoreConfirmThisFrame = true;


        if (_targets.Count == 0)
        {
            _battleController.SetState(new PreformActionState(_battleController));
        }

        SelectTarget(_currentIndex);
        yield break;
    }


    public override IEnumerator Execute()
    {
        while (true)
        {
            if (_ignoreConfirmThisFrame)
            {
                _ignoreConfirmThisFrame = false;
                yield return null;
                continue;
            }

            HandleInput();
            if (InputSystemController.Instance.GetUISubmitPressed() && TryConfirmSelection())
                yield break;
            if (InputSystemController.Instance.GetUICancelPressed())
            {
                _battleController.SetState(new PlayInputState(_battleController));
                yield break;
            }

            yield return null;
        }
    }

    public override IEnumerator Exit()
    {
        _battleController.ClearTargetSelection();
        yield break;
    }

    private void HandleInput()
    {
        if (_navigateCooldown > 0)
        {
            _navigateCooldown -= Time.deltaTime;
            return;
        }

        Vector2 navigate = InputSystemController.Instance.GetNavigateInput();

        // 只在水平轴有显著输入时处理方向
        if (Mathf.Abs(navigate.x) < 0.5f)
            return;

        int step = navigate.x > 0 ? 1 : -1; // 向右是 1，左是 -1
        int nextIndex = (_currentIndex + step + _targets.Count) % _targets.Count;
        SelectTarget(nextIndex);
        _navigateCooldown = InputCooldownTime;
    }

    private void SelectTarget(int index)
    {
        if (index < 0 || index >= _targets.Count)
            return;
        _currentIndex = index;
        _battleController.SetSelectedTarget(_targets[_currentIndex]);
    }

    private bool TryConfirmSelection()
    {
        _battleController.CurrentCommand.Target =
            BattleTargeting.BuildSingleTargetRequest(_battleController.CurrentEntity, _targets[_currentIndex]);

        _battleController.SetState(new PreformActionState(_battleController));
        return true;
    }
}