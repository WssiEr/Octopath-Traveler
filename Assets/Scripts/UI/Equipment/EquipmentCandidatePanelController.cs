using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentCandidatePanelController : MonoBehaviour
{
    [Header("Header")] [SerializeField] private TMP_Text slotNameText;

    [SerializeField] private Image slotIconImage;

    [Header("List")] [SerializeField] private RectTransform candidateListRoot;

    [SerializeField] private EquipmentCandidateButton _candidateButtonPrefab;

    private readonly List<EquipmentCandidateButton> _buttons = new();
    private readonly List<EquipmentItemSO> _candidates = new();

    public event Action<int> OnSelectedIndexChanged;
    public event Action<int> OnCandidateClicked;

    public Button GetFirstButton() => _buttons[0].Button;
    public EquipmentItemSO GetSelectedCandidate(int candidateIndex) => _candidates[candidateIndex];

    public void OpenForSlot(EquipSlot slot, CharacterRuntimeData member, string slotDisplayName, Sprite slotIcon)
    {
        RefreshHeader(slotDisplayName, slotIcon);
        RebuildCandidates(slot);
    }

    public void RebuildCandidates(EquipSlot slot)
    {
        _candidates.Clear();
        ClearButtons();

        InventoryManager inventory = InventoryManager.Instance;
        PartyManager partyManager = PartyManager.Instance;

        _candidates.AddRange(EquipmentService.BuildCandidates(inventory, slot));

        for (int i = 0; i < _candidates.Count; i++)
        {
            int avaiableCount = EquipmentService.GetAvailableItemCount(inventory, partyManager, _candidates[i]);
            EquipmentCandidateButton candidateButton = Instantiate(_candidateButtonPrefab, candidateListRoot);

            bool isInterable = _candidates[i] == null || avaiableCount > 0;
            candidateButton.Setup(i, _candidates[i], avaiableCount, isInterable, inventory.IconSet);
            _buttons.Add(candidateButton);

            candidateButton.OnSelect += HandleCandidateSelected;
            candidateButton.OnClick += HandleCandidateClicked;
            Debug.Log(
                $"[Rebuild] i={i}, item={_candidates[i]?.ItemName ?? "无装备"}, avaiableCount={avaiableCount}, isInterable={isInterable}");
        }
    }

    private void RefreshHeader(string slotDisplayName, Sprite slotIcon)
    {
        slotNameText.text = slotDisplayName;
        slotIconImage.sprite = slotIcon;
        slotIconImage.enabled = slotIcon != null;
    }

    public void ClosePanel()
    {
        _candidates.Clear();
        ClearButtons();
    }

    private void ClearButtons()
    {
        for (int i = 0; i < _buttons.Count; i++)
        {
            if (_buttons[i] != null)
                Destroy(_buttons[i].gameObject);
        }

        _buttons.Clear();
    }

    private void HandleCandidateClicked(int index)
    {
        OnCandidateClicked?.Invoke(index);
    }

    private void HandleCandidateSelected(int index)
    {
        Debug.Log($"[CandidatePanel] HandleCandidateSelected index={index}");
        OnSelectedIndexChanged?.Invoke(index);
    }
}