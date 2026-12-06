using SFrameWork.Event;
using UnityEngine;

public class BattleHealthBarController : MonoBehaviour, IEventReceiver<BattleStartEvent>
{
    [SerializeField] private HealthBar healthBarPrefab;

    private void OnEnable()
    {
        EventBus.Subscribe(this);
    }
    private void OnDisable()
    {
        EventBus.Unsubscribe(this);
    }

    // 重新构建血条UI
    private void RebulidHealthBar()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
        
    }
    public void OnEvent(BattleStartEvent evt)
    {
        throw new NotImplementedException();
    }
}
