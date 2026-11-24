// SceneController.cs
using UnityEngine;

public abstract class SceneController : MonoBehaviour
{
    protected IScenePhase CurrentPhase { get; private set; }

    protected void ChangePhase(IScenePhase nextPhase)
    {
        CurrentPhase?.Exit();
        CurrentPhase = nextPhase;
        CurrentPhase?.Enter();
    }

    protected virtual void Update()
    {
        CurrentPhase?.Tick();
    }
}