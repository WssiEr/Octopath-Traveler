using SFrameWork.Event;
using UnityEngine;

public class StealAction : ActionBase
{
    public List<InventoryItem> itemsToSteal;

    public override void TriggerAction(AllyDefinitionSO interactor)
    {
        EventBus.Publish(new PanelRequestEvent(this));
    }

    public bool TrySteal(ItemDefinitionSO interactor)
    {
        bool success = UnityEngine.Random.value <= Mathf.Clamp01(interactor.RarityWeight / 100);
        if (success)
        {
            InventoryManager.Instance.AddItem(interactor, 1);
            for (int i = 0; i < itemsToSteal.Count; i++)
            {
                if (itemsToSteal[i].ItemDefinition != interactor)
                    continue;
                itemsToSteal.RemoveAt(i);
            }
        }
        return success;
    }
}
