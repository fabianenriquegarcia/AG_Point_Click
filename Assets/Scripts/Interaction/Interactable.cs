// Interaction/Interactable.cs
// Clase base de todo objeto interactuable: punto de interacción, texto de examinar,
// y el perfil de interacción (cursor/hover/click) que leerán CursorManager y PlayerInput.
using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private Transform _interactionPoint;
    [SerializeField] private string _examineText = "No veo nada especial Watson jaja.";

    [Header("Perfil de interacción (hover/cursor/click)")]
    [SerializeField] private InteractionProfile _profile;
    [SerializeField] private string _hoverLabelText;

    public Transform interactionPoint => _interactionPoint;
    public string examineText => _examineText;
    public InteractionProfile profile => _profile;
    public string hoverLabelText => _hoverLabelText;

    public virtual void Interact()
    {
        Debug.Log($"[Interactable] Interactuando con {gameObject.name}");
    }

    public virtual void Examine()
    {
        ThoughtBubble.Instance?.Show(_examineText);
    }

    // Permite cambiar el perfil en runtime (ej. un GameEvent que vuelve examinable a un objeto).
    public void SetProfile(InteractionProfile newProfile)
    {
        _profile = newProfile;
    }
}