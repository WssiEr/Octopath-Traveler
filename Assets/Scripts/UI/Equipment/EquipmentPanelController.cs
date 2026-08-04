using NUnit.Framework;
using TMPro;
using UnityEngine;

public class EquipmentPanelController : PanelController
{
    private enum FocusLayer
    {
        CharacterTab,
        SlotList,
        CandidateList
    }

    [SerializeField] private RectTransform tabRoot;
    [SerializeField] private CanvasGroup tabCanvasGroup;
    [SerializeField] private EquipmentCharacterTabButton tabPrefab;

    [Header("Slot Buttons")] [SerializeField]
    private EquipmentSlotButton[] slotButtons;

    [SerializeField] private CanvasGroup slotListCanvasGroup;
    //[SerializeField] private RectTransform slotListRoot;

    [Header(("Left Category Name"))] [SerializeField]
    private TMP_Text[] leftCategoryNameTexts;

    [SerializeField] private Color leftCategoryEnableColor = Color.black;
    [SerializeField] private Color leftCategoryDisableColor = Color.gray;

    [Header("Header")] [SerializeField] private TMP_Text memberNameText;

    [Header("Stat Preview")] [SerializeField]
    private EquipmentStatPreview statPreviewPanel;

    [Header("Candidate Panel")] [SerializeField]
    GameObject candidatePanelRoot;

    [SerializeField] private EquipmentCandidatePanelController candidatePanelController;

    #region 代码周期

    private void Awake()
    {
        candidatePanelController.OnSelectedIndexChanged += OnCandidateSeclected;
        candidatePanelController.OnCandidateClicked += OnCandidateClicked;
    }

    void OnDestroy()
    {
        candidatePanelController.OnSelectedIndexChanged -= OnCandidateSeclected;
        candidatePanelController.OnCandidateClicked -= OnCandidateClicked;
    }

    #endregion

    #region 缓存

    private List<EquipmentCharacterTabButton> _tabButtons = new();
    private List<CharacterRuntimeData> _partyMembers = new();

    private int _memberIndex;
    private int _slotIndex;

    private FocusLayer _focusLayer = FocusLayer.CharacterTab;

    private CharacterRuntimeData CurrentMember =>
        _memberIndex >= 0 && _memberIndex < _partyMembers.Count ? _partyMembers[_memberIndex] : null;

    #endregion

    #region 返回逻辑

    public override bool HandleCancelInput()
    {
        if (candidatePanelRoot.activeInHierarchy)
        {
            EnterSlotLayer();
            return true;
        }

        if (_focusLayer == FocusLayer.SlotList)
        {
            EnterCharacterTabLayer();
            return true;
        }

        return false;
    }

    private void CloseCandidateListInternal()
    {
        candidatePanelController.ClosePanel();
        candidatePanelRoot.SetActive(false);
    }

    #endregion

    public void SetupWithPartyMember(List<CharacterRuntimeData> partyMembers)
    {
        _partyMembers.Clear();

        if (partyMembers is null) return;
        for (int i = 0; i < partyMembers.Count; i++)
        {
            var member = partyMembers[i];
            if (member == null) continue;
            _partyMembers.Add(member);
        }

        BulidCharacterTabe();
        ClampMemberIndex();
        RefreshCurrentMemberView();
        EnterCharacterTabLayer();
    }


    private void BulidCharacterTabe()
    {
        ClearTabButtons();
        for (int i = 0; i < _partyMembers.Count; i++)
        {
            var tab = Instantiate(tabPrefab, tabRoot);
            tab.Setup(_partyMembers[i], i, OnSelectTab, OnClickedTab);
            tab.SetSelectedVisual(i == _memberIndex);
            _tabButtons.Add(tab);
        }
    }

    private void RefreshCurrentMemberView()
    {
        memberNameText.text = CurrentMember?.DisplayName;
        for (int i = 0; i < FixedSlotOrder.Length; i++)
        {
            EquipmentSlotButton slotButton = slotButtons[i];
            EquipSlot slot = FixedSlotOrder[i];
            EquipmentItemSO equipmentItem = CurrentMember?.GetEquippedItem(slot);
            //TODO:装备槽回调函数
            slotButton.gameObject.SetActive(true);
            slotButton.Setup(equipmentItem, i, OnSlotSelected, OnSlotClicked, IsSlotUasableFormember(CurrentMember, i));
        }

        //TODO:装备插槽对比
        statPreviewPanel.Refresh(CurrentMember.GetTotalStats(), CurrentMember.GetTotalStats(), false);
        UpdateTabSelectionVisual();
        RefreshLeftCategoryColors(CurrentMember);
    }


    private void RefreshLeftCategoryColors(CharacterRuntimeData member)
    {
        for (int i = 0; i < leftCategoryNameTexts.Length; i++)
        {
            leftCategoryNameTexts[i].color =
                IsSlotUasableFormember(member, i) ? leftCategoryEnableColor : leftCategoryDisableColor;
        }
    }

    private bool IsSlotUasableFormember(CharacterRuntimeData member, int slotIndex)
    {
        if (slotIndex >= WeaponSlotTypes.Length)
            return true;
        return member.Definition is AllyDefinitionSO allyDef && allyDef.CanEquipWeaponType(WeaponSlotTypes[slotIndex]);
    }


    private void ClearTabButtons()
    {
        for (int i = 0; i < _tabButtons.Count; i++)
        {
            Destroy(_tabButtons[i].gameObject);
        }

        _tabButtons.Clear();
    }

    private void ClampMemberIndex()
    {
        _memberIndex = _tabButtons.Count > 0 ? Mathf.Clamp(_memberIndex, 0, _tabButtons.Count - 1) : 0;
    }

    private void EnterCharacterTabLayer()
    {
        _focusLayer = FocusLayer.CharacterTab;
        SetCharacterTabInteractable(true);
        UpdateTabSelectionVisual();
        SetSlotListInteractable(false);

        _memberIndex = Mathf.Clamp(_memberIndex, 0, _partyMembers.Count - 1);
        FirstButton = _tabButtons[_memberIndex].Button;
        SetDefaultSelection();
    }

    private void SetCharacterTabInteractable(bool interactable)
    {
        tabCanvasGroup.interactable = interactable;
        for (int i = 0; i < _tabButtons.Count; i++)
        {
            _tabButtons[i].Button.interactable = interactable;
        }
    }

    private void UpdateTabSelectionVisual()
    {
        for (int i = 0; i < _tabButtons.Count; i++)
        {
            _tabButtons[i].SetSelectedVisual(i == _memberIndex);
        }
    }

    private void OnClickedTab(int index)
    {
        OnSelectTab(index);
        EnterSlotLayer();
    }

    private void OnSelectTab(int index)
    {
        _memberIndex = index;
        RefreshCurrentMemberView();
    }

    private void OnSlotClicked(int index)
    {
        OnSlotSelected(index);
        OpenCandidateList(index);
    }

    private void OnSlotSelected(int index)
    {
        if (CurrentMember == null || statPreviewPanel == null)
            return;
        statPreviewPanel.Refresh(CurrentMember.GetTotalStats(), CurrentMember.GetTotalStats(), false);
    }

    #region 装备Slot Layer

    private void EnterSlotLayer()
    {
        _focusLayer = FocusLayer.SlotList;
        CloseCandidateListInternal();
        SetCharacterTabInteractable(false);
        EnsureSelectedSlotValid();
        SetSlotListInteractable(true);
        if (_slotIndex >= slotButtons.Length) return;
        FirstButton = slotButtons[_slotIndex].Button;
        SetDefaultSelection();
    }

    private void EnsureSelectedSlotValid()
    {
        if (IsSlotIndexUsable(_slotIndex)) return;
        for (int i = 0; i < FixedSlotOrder.Length; i++)
        {
            if (IsSlotIndexUsable(i))
            {
                _slotIndex = i;
                return;
            }
        }

        _slotIndex = -1;
    }

    private void SetSlotListInteractable(bool interactable)
    {
        slotListCanvasGroup.interactable = interactable;
        for (int i = 0; i < slotButtons.Length; i++)
        {
            slotButtons[i].SetInputEnabled(interactable);
        }
    }

    private bool IsSlotIndexUsable(int index) =>
        index >= 0 && index < FixedSlotOrder.Length && IsSlotUasableFormember(CurrentMember, index);

    #endregion

    #region 可选择装备面板

    private void OpenCandidateList(int slotIndex)
    {
        SetSlotListInteractable(false);
        SetCharacterTabInteractable(false);
        candidatePanelRoot.SetActive(true);
        EquipSlot slot = FixedSlotOrder[slotIndex];
        string slotName = leftCategoryNameTexts[slotIndex].text;
        candidatePanelController.OpenForSlot(slot, CurrentMember, slotName, slotButtons[slotIndex].SlotIconSprite);

        _focusLayer = FocusLayer.CandidateList;
        _slotIndex = slotIndex;
        FirstButton = candidatePanelController.GetFirstButton();
        SetDefaultSelection();
        UpdateCandidatePreview(0);
    }

    public void CloseCandidateList()
    {
        candidatePanelRoot.SetActive(false);
        SetSlotListInteractable(true);
        SetCharacterTabInteractable(true);
        _focusLayer = FocusLayer.SlotList;
    }

    private void OnCandidateSeclected(int index)
    {
        Debug.Log($"[EquipmentPanel] OnCandidateSeclected index={index}");
        UpdateCandidatePreview(index);
    }

    private void OnCandidateClicked(int index)
    {
        var slot = FixedSlotOrder[_slotIndex];
        EquipmentItemSO targetItem = candidatePanelController.GetSelectedCandidate(index);
        if (CurrentMember.GetEquippedItem(slot) == targetItem) return;
        CurrentMember.SetEquippedItem(slot, targetItem);
        RefreshCurrentMemberView();
        OpenCandidateList(_slotIndex);
    }

    private void UpdateCandidatePreview(int candidateIndex)
    {
        if (!IsSlotIndexUsable(_slotIndex))
            return;
        EquipSlot slot = FixedSlotOrder[_slotIndex];
        EquipmentItemSO previewItem = candidatePanelController.GetSelectedCandidate(candidateIndex);

        RefreshPreview(slot, previewItem, true);
        Debug.Log("当前物品" + previewItem);
    }

    private void RefreshPreview(EquipSlot slot, EquipmentItemSO previewItem, bool isInPreviewMode)
    {
        var currentTotal = CurrentMember.GetTotalStats();
        var previewTotal = EquipmentService.BulidPreviewTotalStats(CurrentMember, slot, previewItem);

        Debug.Log($"[RefreshPreview] previewItem={previewItem?.ItemName ?? "无装备"}, " +
                  $"curHP={currentTotal.MaxHP} preHP={previewTotal.MaxHP}, " +
                  $"curPAtk={currentTotal.PAtk} prePAtk={previewTotal.PAtk}");

        statPreviewPanel.Refresh(currentTotal, previewTotal, isInPreviewMode);
    }

    #endregion


    #region 固定槽位顺序

    private readonly WeaponType[] WeaponSlotTypes =
    {
        WeaponType.Sword,
        WeaponType.Spear,
        WeaponType.Dagger,
        WeaponType.Axe,
        WeaponType.Bow,
        WeaponType.Staff
    };

    private readonly EquipSlot[] FixedSlotOrder =
    {
        EquipSlot.Sword,
        EquipSlot.Spear,
        EquipSlot.Dagger,
        EquipSlot.Axe,
        EquipSlot.Bow,
        EquipSlot.Staff,
        EquipSlot.Shield,
        EquipSlot.Head,
        EquipSlot.Body,
        EquipSlot.Accessory1,
        EquipSlot.Accessory2
    };

    #endregion
}