using TMPro;
using UnityEngine;

public class EquipmentStatCompareRow : MonoBehaviour
{
    [SerializeField] private TMP_Text currentValueText;
    [SerializeField] private TMP_Text modifyValueText;

    [Header("Colors")] [SerializeField] private Color increaseColor;
    [SerializeField] private Color decreaseColor;

    public void SetRaw(int currentValue, int previewValue, bool isInPreviewMode = true)
    {
        currentValueText.text = currentValue.ToString();

        if (!isInPreviewMode || previewValue == currentValue)
        {
            modifyValueText.text = "";
            Debug.Log(
                $"[SetRaw] SKIP - isPreview={isInPreviewMode}, current={currentValue}, preview={previewValue}, equal={previewValue == currentValue}");
            return;
        }

        modifyValueText.text = "->" + previewValue.ToString();
        Debug.Log($"[SetRaw] current={currentValue}, preview={previewValue}, modifyText={modifyValueText.text}, " +
                  $"modifyColor={modifyValueText.color}, increaseColor={increaseColor}, decreaseColor={decreaseColor}, " +
                  $"activeInHierarchy={modifyValueText.gameObject.activeInHierarchy}, enabled={modifyValueText.enabled}");

        //set color
        if (previewValue > currentValue)
        {
            modifyValueText.color = increaseColor;
        }
        else
        {
            modifyValueText.color = decreaseColor;
        }
    }
}