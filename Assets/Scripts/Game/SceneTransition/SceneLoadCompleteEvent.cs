using SFrameWork.Event;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoadCompleteEvent : IEvent
{
    public readonly Scene LoadedScene;
    public readonly GameMode ModeAfterLoad;

    public SceneLoadCompleteEvent(Scene loadedScene, GameMode modeAfterLoad)
    {
        LoadedScene = loadedScene;
        ModeAfterLoad = modeAfterLoad;
    }
}