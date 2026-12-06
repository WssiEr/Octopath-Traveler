using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("Health Bar")]
    [SerializeField] private TextMeshProUGUI characterName;
    [SerializeField] private TMP_Text hpMount;
    [SerializeField] private Slider hpSlider;

    [SerializeField] private TMP_Text spMount;
    [SerializeField] private Slider spSlider;

    [SerializeField] private Slider bpSlider;

    [Header("HighLight")]
    [SerializeField] private RectTransform highlightRect;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite activeBackground;
    [SerializeField] private float activeScale = 1.2f;

    private BattleEntity _targetEntity;
    private Sprite _normalBackground;
    private Vector3 _baseScale = Vector3.one;

}
