/*
 * 文件名：ActionMenuButton.cs
 * 功能描述：
 *   - 控制交互菜单中的单个行动按钮显示
 *   - 根据 ActionCommandInfo 设置按钮图标、文本和点击回调
 *
 * 备注：
 *   - 每次设置按钮时会先清空旧监听，避免重复绑定
 *   - 主要由 InteractionUIController 在生成菜单按钮时调用
 */

using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;
public class ActionMenuButton : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private TMP_Text _buttonText;
    [SerializeField] private Button _button;

    /// <summary>
    /// 初始化组件引用和运行时数据。
    /// </summary>
    void Awake()
    {
        _button = GetComponent<Button>();
    }

    /// <summary>
    /// 设置行动按钮的图标、文本和点击回调。
    /// </summary>
    /// <param name="commandInfo">命令数据</param>
    /// <param name="action">按钮回调</param>
    public void SetButton(ActionCommandInfo commandInfo, UnityAction action)
    {
        _icon.sprite = commandInfo.Icon;
        _buttonText.text = commandInfo.DisplayName;
        if (_button is not null)
        {
            _button.onClick.RemoveAllListeners();
            _button.onClick.AddListener(action);
        }
    }

}
