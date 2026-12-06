using System.Collections;
using Game.SceneTransition;
using SFrameWork.Event;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

public class SceneLoadManager : Singleton<SceneLoadManager>
{
    [SerializeField] private AssetReference menuScene;

    public AssetReference activeScene;

    private bool isLoading = false;
    [SerializeField, Range(0.01f, 2f)] private float postLoadBlackScreenDuration = 0.35f;

    private AsyncOperationHandle<SceneInstance>? currentSceneHandle;

    protected override void Awake()
    {
        base.Awake();
        var loadHandle = Addressables.LoadSceneAsync(activeScene, LoadSceneMode.Additive);
        currentSceneHandle = loadHandle;

        loadHandle.Completed += (handle) =>
        {
            if (handle.Status != AsyncOperationStatus.Succeeded)
                return;
            SceneManager.SetActiveScene(handle.Result.Scene);
            EventBus.Publish(new SceneLoadCompleteEvent(handle.Result.Scene, GameModeManager.Instance.CurrentGameMode));
        };
    }

    public void RequestLoad(SceneLoadRequest request)
    {
        if (isLoading) return;
        isLoading = true;
        StartCoroutine(LoadFlow(request));
    }

    private IEnumerator LoadFlow(SceneLoadRequest request)
    {
        yield return null;
        try
        {
            //1.先切换到过渡模式，关闭当前场景输入
            GameModeManager.Instance.RequestChangeMode(GameMode.InteractionMenu);
            //2.根据请求配置淡入淡出效果
            FadeController.Instance.SetStyle(request.fadeStyle);
            FadeController.Instance.SetNextFadeDurations(request.FadeOutDurationOverride,
                request.FadeInDurationOverride);
            //3.等待动画效果完成后再开始加载场景
            bool fadeOutComplete = false;
            FadeController.Instance.FadeOut(() => { fadeOutComplete = true; });
            yield return new WaitUntil(() => fadeOutComplete);
            //4.如果旧场景还在 将其卸载
            if (currentSceneHandle.HasValue && currentSceneHandle.Value.IsValid())
            {
                yield return Addressables.UnloadSceneAsync(currentSceneHandle.Value, true);
            }

            //5.加载新场景
            var loadHandle = Addressables.LoadSceneAsync(request.Scene, LoadSceneMode.Additive, true);
            yield return loadHandle;

            bool loadSuccessed = loadHandle.Status == AsyncOperationStatus.Succeeded;
            if (loadSuccessed)
            {
                currentSceneHandle = loadHandle;
                activeScene = request.Scene;
                SceneManager.SetActiveScene(loadHandle.Result.Scene);

                //TODO:6.加载成功后先做落点定位，再广播场景完成事件
                EventBus.Publish(new SceneLoadCompleteEvent(loadHandle.Result.Scene, request.ModeAfterLoad));
            }
            else
            {
                Debug.Log($"Scene load failed: {request.Scene}");
            }

            //7.如果这次是回探索场景，在黑屏过程中恢复人物队伍 再开始淡入;
            bool restoreExploreModeBeforeFadeIn = loadSuccessed && request.ModeAfterLoad == GameMode.Explore;
            if (restoreExploreModeBeforeFadeIn)
            {
                GameModeManager.Instance.RequestChangeMode(GameMode.Explore);

                yield return null;
                //TODO:调整摄像机位置
            }

            //8.留一会做缓冲
            yield return new WaitForSeconds(postLoadBlackScreenDuration);

            //9.开始淡入
            bool fadeInComplete = false;
            FadeController.Instance.FadeIn(() => { fadeInComplete = true; });
            yield return new WaitUntil(() => fadeInComplete);

            //10.如果目标不是Explore 保持淡入后再切模式
            if (!restoreExploreModeBeforeFadeIn && loadSuccessed)
            {
                GameModeManager.Instance.RequestChangeMode(request.ModeAfterLoad);
            }
        }
        finally
        {
            isLoading = false;
        }
    }
}