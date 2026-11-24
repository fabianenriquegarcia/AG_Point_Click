using System;

public static class GameEvents
{
    public static event Action OnChargeStarted;
    public static event Action<float> OnChargeProgress;   // 0 a 1
    public static event Action OnChargeCompleted;          // ¡BOOM!
    public static event Action OnPlayerBorn;
    public static event Action OnCursorBorn;
    public static event Action<string> OnSceneTransitionRequested;

    public static void RaiseChargeStarted() => OnChargeStarted?.Invoke();
    public static void RaiseChargeProgress(float value) => OnChargeProgress?.Invoke(value);
    public static void RaiseChargeCompleted() => OnChargeCompleted?.Invoke();
    public static void RaisePlayerBorn() => OnPlayerBorn?.Invoke();
    public static void RaiseCursorBorn() => OnCursorBorn?.Invoke();
    public static void RaiseSceneTransitionRequested(string sceneName)
        => OnSceneTransitionRequested?.Invoke(sceneName);
}
