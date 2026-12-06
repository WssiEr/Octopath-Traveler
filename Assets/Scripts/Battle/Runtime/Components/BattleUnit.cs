using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// 战斗单位组件，管理角色的基础功能（动画、渲染器、目标选择等）
/// </summary>
public class BattleUnit : MonoBehaviour
{
    public BattleEntity Entity { get; private set; }

    [Header("Base Components")] [SerializeField]
    private Animator animator;

    [SerializeField] private SpriteRenderer spriteRenderer;

    [FormerlySerializedAs("hitPosition")] [Header("目标选择光标")] [SerializeField]
    private Transform hitPoint;

    [SerializeField] private SpriteRenderer targetCursorRenderer;

    private void Awake()
    {
        targetCursorRenderer.enabled = false;
        UpdateTargetCursorPosition();
    }

    private void UpdateTargetCursorPosition()
    {
        Vector3 worldCenter = spriteRenderer.bounds.center;
        Vector3 localCenter = transform.InverseTransformPoint(worldCenter);
        Vector3 localPos = targetCursorRenderer.transform.position;
        localPos.y = localCenter.y;
        targetCursorRenderer.transform.position = localPos;
        hitPoint.localPosition = localPos;
    }

    public void SetTargetSelection(bool visible)
    {
        if (visible)
            UpdateTargetCursorPosition();
        targetCursorRenderer.enabled = visible;
    }

    public void Bind(BattleEntity entity)
    {
        Entity = entity;
        if (entity.DefinitionSo.battleAnimator != null)
            animator.runtimeAnimatorController = entity.DefinitionSo.battleAnimator;
        UpdateVisuals();
    }

    public void UpdateVisuals()
    {
        if (!Entity.IsAlive)
        {
            animator.SetBool("isDead", true);
            //TODO:死亡动画
            return;
        }

        animator.SetBool("isDead", false);
        float maxHP = Entity.Stats.MaxHP;
        float hpRatio = Mathf.Clamp01(Entity.CurrentHp / maxHP);
        animator.SetFloat("hp01", hpRatio);
    }


    public IEnumerator MoveToPosition(Vector3 targetPos, float duration = 0.5f)
    {
        animator.SetBool("isMoving", true);

        Vector3 startPos = transform.position;
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPos;
        animator.SetBool("isMoving", false);
    }
}