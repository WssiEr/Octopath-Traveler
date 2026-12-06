using SFrameWork.Event;
using UnityEngine;

public class BattleHUDController : MonoBehaviour, IEventReceiver<BattleStartEvent>, IEventReceiver<GameModeChangeEvent>
{
    [Header("HUD Panel")] [SerializeField] private GameObject ctbPanel;
    [SerializeField] private GameObject healthBarPanel;

    private void OnEnable()
    {
        EventBus.Subscribe<BattleStartEvent>(this);
        EventBus.Subscribe<GameModeChangeEvent>(this);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<BattleStartEvent>(this);
        EventBus.Unsubscribe<GameModeChangeEvent>(this);
    }

    private void SetHUDVisiable(bool visiable)
    {
        ctbPanel.SetActive(visiable);
        healthBarPanel.SetActive(visiable);
    }


    public void OnEvent(BattleStartEvent evt)
    {
        SetHUDVisiable(true);
    }

    public void OnEvent(GameModeChangeEvent evt)
    {
        SetHUDVisiable(false);
    }
}