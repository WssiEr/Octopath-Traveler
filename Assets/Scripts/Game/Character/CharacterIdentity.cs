/*
 * 文件名：CharacterIdentity.cs
 * 功能描述：
 *   - 持有角色定义资产，作为角色 GameObject 的身份标识
 *   - 保存和提供角色相关的静态定义数据（名称、职业等）
 *
 * 备注：
 *   - 支持运行时动态切换角色定义
 */

using UnityEngine;

public class CharacterIdentity : MonoBehaviour
{
    [SerializeField] private CharacterDefinitionSO _characterDefinition;

    public CharacterDefinitionSO CharacterDefinition => _characterDefinition;

    /// <summary>
    /// 设置角色身份定义。
    /// </summary>
    /// <param name="characterDefinition">角色定义</param>
    public void SetIdentity(CharacterDefinitionSO characterDefinition)
    {
        _characterDefinition = characterDefinition;
    }
}
