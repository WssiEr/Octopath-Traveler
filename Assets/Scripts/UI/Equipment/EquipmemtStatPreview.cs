using UnityEngine;

public class EquipmentStatPreview : MonoBehaviour
{
    [Serializable]
    public struct StatRowBinding
    {
        public StatType statType;
        public EquipmentStatCompareRow row;
    }

    [SerializeField] private StatRowBinding[] statRows;

    private int ReadStat(StatBlock statBlock, StatType statType)
    {
        switch (statType)
        {
            case StatType.MaxHP: return statBlock.MaxHP;
            case StatType.MaxMP: return statBlock.MaxMP;
            case StatType.PAtk: return statBlock.PAtk;
            case StatType.PDef: return statBlock.PDef;
            case StatType.MAtk: return statBlock.MAtk;
            case StatType.MDef: return statBlock.MDef;
            case StatType.Speed: return statBlock.Speed;
            case StatType.Accuracy: return statBlock.Accuracy;
            case StatType.Evasion: return statBlock.Evasion;
            default: return 0;
        }
    }

    public void Refresh(StatBlock currentStat, StatBlock previewStat, bool isInPreviewMode = true)
    {
        for (int i = 0; i < statRows.Length; i++)
        {
            var binding = statRows[i];
            int current = ReadStat(currentStat, binding.statType);
            int preview = ReadStat(previewStat, binding.statType);

            binding.row.SetRaw(current, preview, isInPreviewMode);
        }
    }
}