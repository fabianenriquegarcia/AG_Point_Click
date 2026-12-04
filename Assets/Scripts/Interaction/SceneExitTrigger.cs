using UnityEngine;

public class SceneExitTrigger : MonoBehaviour
{
    [SerializeField] private string _targetSceneName = "Escena_1";
    private bool _triggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_triggered) return;

        // Verificamos que quien entró sea el jugador
        if (other.GetComponent<PlayerController>() != null)
        {
            _triggered = true;
            GameEvents.RaiseSceneTransitionRequested(_targetSceneName);
        }
    }
}