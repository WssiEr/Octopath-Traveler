using System.Collections;
using Battle.Core.Models;

namespace Battle.Core.FSM;

public class PlayInputState : BattleState
{
    private bool _inputReceived;

    public PlayInputState(BattleController battleController) : base(battleController)
    {
    }

    public override IEnumerator Enter()
    {
        yield return MoveCurrentEntityToActionPosition();
        BattleCommandUI.Instance.RequestInput(_battleController.CurrentEntity, OnCommandSelected);
        yield break;
    }


    public override IEnumerator Execute()
    {
        while (!_inputReceived)
            yield return null;

        _battleController.SetState(NeedsTargetSelection()
            ? new TargetSelectionState(_battleController)
            : new PreformActionState(_battleController));
        yield break;
    }

    public IEnumerator MoveCurrentEntityToActionPosition()
    {
        var actionPos = _battleController.BattleFieldManager.GetActionPos();
        yield return _battleController.StartCoroutine(_battleController.CurrentEntity.Unit.MoveToPosition(actionPos));
    }


    public bool NeedsTargetSelection()
    {
        return _battleController.CurrentCommand.CommandType == BattleCommandType.Attack;
    }

    #region UI回调

    private void OnCommandSelected(BattleCommandType type)
    {
        switch (type)
        {
            case BattleCommandType.Attack:
                ConfirmInput(BattleCommandRequest.CreateAttack(BattleTargetRequest.FromType(TargetType.SingleEnemy)));
                break;
            case BattleCommandType.Defend:
                ConfirmInput(BattleCommandRequest.CreateDefend());
                break;
            // case BattleCommandType.Item:
            //     ConfirmInput(BattleCommandRequest.CreateItem());
            //     break;
            // case BattleCommandType.Escape:
            //     ConfirmInput(BattleCommandRequest.CreateEscape());
            //     break;
        }
    }

    private void ConfirmInput(BattleCommandRequest command)
    {
        _battleController.CurrentCommand = command;
        _inputReceived = true;
    }

    #endregion
}