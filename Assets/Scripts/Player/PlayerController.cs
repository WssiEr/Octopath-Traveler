/*
 * 文件名：PlayerController.cs
 * 功能描述：
 *   - 控制玩家角色在探索场景中的移动
 *   - 读取输入方向，驱动 CharacterController 位移和 Animator 动画参数
 *
 * 备注：
 *   - 当前包含基础重力和贴地处理
 *   - 移动输入由 InputSystemController 统一提供
 */

public class PlayerController : MonoBehaviour
{
    private CharacterController _characterController;
    private Animator _animator;

    [SerializeField] private float _speed = 5f;
    private bool isMoving;
    private Vector2 movementInput;

    [Header("Gravity")]
    private float gravity = -9.81f;
    private float groundSnapForce = -2f;
    private float maxVelocity = -40f;
    private float verticalVelocity;

    /// <summary>
    /// 初始化组件引用和运行时数据。
    /// </summary>
    void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _animator = GetComponentInChildren<Animator>();
    }

    /// <summary>
    /// 每帧处理当前对象的业务逻辑。
    /// </summary>
    private void Update()
    {
        Movement();
        SetAnimation();
    }

    /// <summary>
    /// 根据移动输入更新玩家移动动画状态。
    /// </summary>
    private void SetAnimation()
    {
        if (_animator is null)
            return;
        isMoving = movementInput.magnitude > 0.1f;
        _animator.SetBool("isMoving", isMoving);
    }

    /// <summary>
    /// 读取移动输入并驱动玩家位移和重力。
    /// </summary>
    private void Movement()
    {
        var input = InputSystemController.Instance;
        if (input is null)
            return;
        movementInput = input.GetMovementInput();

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

        Vector3 velocity = new(movementInput.x, 0, movementInput.y);
        velocity.y = verticalVelocity;

        _characterController.Move(velocity * Time.deltaTime * _speed);

        if (isMoving)
        {
            _animator.SetFloat("moveX", movementInput.x);
            _animator.SetFloat("moveY", movementInput.y);
        }
    }
}
