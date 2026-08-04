/*
 * 文件名：FieldFollower.cs
 * 业务说明：说明 FieldFollower 脚本的业务职责，便于快速查看代码用途。
 */

using UnityEngine;

public class FieldFollower : MonoBehaviour
{
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private Animator animator;

    [Header("Animator Params")]
    [SerializeField] private string isMovingParam = "isMoving";
    [SerializeField] private string moveXParam = "moveX";
    [SerializeField] private string moveYParam = "moveY";

    [Header("Gravity")]
    [SerializeField] private float gravity = -25f;
    [SerializeField] private float groundSnapForce = -2f;
    [SerializeField] private float maxVelocity = -40f;

    [Header("最小位移阈值")]
    [SerializeField] private float minMoveThreshold = 0.001f;
    private float verticalVelocity;


    #region 对外接口

    /// <summary>
    /// 设置跟随者角色表现。
    /// </summary>
    /// <param name="definition">角色定义</param>
    public void SetupFollower(CharacterDefinitionSO definition)
    {
        animator.runtimeAnimatorController = definition.fieldAnimator;
    }

    /// <summary>
    /// 移动跟随者到目标位置。
    /// </summary>
    /// <param name="targetPosition">目标位置</param>
    /// <param name="speed">移动速度</param>
    public void MoveTo(Vector3 targetPosition, float speed)
    {
        Vector3 toTarget = targetPosition - transform.position;
        toTarget.y = 0;

        Vector3 horizontalStep = Vector3.ClampMagnitude(toTarget, Mathf.Max(0f, speed) * Time.deltaTime);

        bool isGrounded = _characterController.isGrounded;
        if (isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = groundSnapForce;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
            if (verticalVelocity < maxVelocity)
                verticalVelocity = maxVelocity;
        }

        Vector3 movement = horizontalStep;
        movement.y = verticalVelocity * Time.deltaTime;

        _characterController.Move(movement);

        UpdateAnimation(horizontalStep);

    }
    #endregion 

    /// <summary>
    /// 根据移动步长更新动画参数。
    /// </summary>
    /// <param name="step">移动步长</param>
    private void UpdateAnimation(Vector3 step)
    {
        bool isMoving = step.sqrMagnitude > minMoveThreshold * minMoveThreshold;
        animator.SetBool(isMovingParam, isMoving);

        if (isMoving)
        {
            animator.SetFloat(moveXParam, step.x);
            animator.SetFloat(moveYParam, step.z);

        }
    }

    /// <summary>
    /// 立即移动跟随者到指定位置。
    /// </summary>
    /// <param name="position">目标位置</param>
    public void SnapTo(Vector3 position)
    {
        bool enabled = _characterController.enabled;
        _characterController.enabled = false;
        transform.position = position;
        _characterController.enabled = enabled;

        verticalVelocity = 0f;
    }

}
