using UnityEngine.AddressableAssets;

namespace Game.SceneTransition;

public struct SceneLoadRequest
{
    public readonly AssetReference Scene;
    public readonly FadeStyle fadeStyle;
    public readonly GameMode ModeAfterLoad;
    public readonly string SpawnPointId;

    public readonly float FadeOutDurationOverride;
    public readonly float FadeInDurationOverride;

    public SceneLoadRequest(AssetReference scene, FadeStyle fadeStyle, GameMode modeAfterLoad,
        string spawnPointId = null,
        float fadeOutDurationOverride = -1, float fadeInDurationOverride = -1)
    {
        Scene = scene;
        this.fadeStyle = fadeStyle;
        ModeAfterLoad = modeAfterLoad;
        SpawnPointId = spawnPointId;
        FadeOutDurationOverride = fadeOutDurationOverride;
        FadeInDurationOverride = fadeInDurationOverride;
    }
}