/*
 * 文件名：CameraModeController.cs
 * 功能描述：
 *   - 根据当前游戏模式切换场景中的相机视角
 *   - 监听游戏模式变化事件，在探索和战斗模式之间启用对应相机
 *
 * 备注：
 *   - 当前主要支持探索相机和战斗相机的显隐切换
 *   - 后续可扩展更多相机视图类型
 */

using SFrameWork.Event;

public class CameraModeController : MonoBehaviour, IEventReceiver<GameModeChangeEvent>
{
    [Header("Cameras")]
    [SerializeField] private GameObject followCamera;
    [SerializeField] private GameObject battleCamera;

    /// <summary>
    /// 启用对象时注册事件或初始化状态。
    /// </summary>
    private void OnEnable()
    {
        EventBus.Subscribe<GameModeChangeEvent>(this);
    }

    /// <summary>
    /// 禁用对象时取消事件注册并清理状态。
    /// </summary>
    private void OnDisable()
    {
        EventBus.Unsubscribe<GameModeChangeEvent>(this);
    }
    /// <summary>
    /// 响应事件总线分发的事件。
    /// </summary>
    /// <param name="evt">事件数据</param>
    public void OnEvent(GameModeChangeEvent evt)
    {
        switch (evt.newMode)
        {
            case GameMode.Explore:
                SetCameraView(CameraView.Explore);
                break;
            case GameMode.Battle:
                SetCameraView(CameraView.Battle);
                break;
        }
    }

    /// <summary>
    /// 切换当前启用的相机视角。
    /// </summary>
    /// <param name="view">相机视角</param>
    public void SetCameraView(CameraView view)
    {
        bool followCameraActive = false;
        bool battleCameraActive = false;

        switch (view)
        {
            case CameraView.Explore:
                followCameraActive = true;
                break;
            case CameraView.Battle:
                battleCameraActive = true;
                break;
        }
        followCamera.SetActive(followCameraActive);
        battleCamera.SetActive(battleCameraActive);
    }
}

