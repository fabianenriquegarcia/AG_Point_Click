// Interaction/SceneExitTrigger.cs
// Collider 2D que detecta al jugador y dispara GameEvents.RaiseSceneTransitionRequested.
// Chequea tanto OnTriggerEnter2D como OnTriggerStay2D, por si el jugador llega a spawnear ya adentro del área.
using UnityEngine;

public class SceneExitTrigger : MonoBehaviour
{
    [SerializeField] private string _targetSceneName = "Escena_1";
    private bool _triggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryTriggerExit(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryTriggerExit(other);
    }

    private void TryTriggerExit(Collider2D other)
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