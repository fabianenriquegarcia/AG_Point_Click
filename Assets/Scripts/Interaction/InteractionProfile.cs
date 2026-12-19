// Interaction/InteractionProfile.cs
// "Ficha" reusable: define cómo responde un Interactable al pasar el mouse y al hacer click
// (qué cursor mostrar, si hay texto corto en hover, y si el click dispara el examen largo).
using UnityEngine;

[CreateAssetMenu(fileName = "NuevoInteractionProfile", menuName = "Aventura/Interaction Profile")]
public class InteractionProfile : ScriptableObject
{
    [Header("Cursor al pasar el mouse")]
    [SerializeField] private CursorType _hoverCursor; // null = el cursor no cambia (queda patitas)

    [Header("Texto corto en hover")]
    [SerializeField] private bool _showHoverLabel;

    [Header("Click")]
    [SerializeField] private bool _clickTriggersExamine = true;
    [SerializeField] private bool _allowWalkOnClick = true;

    public CursorType hoverCursor => _hoverCursor;
    public bool showHoverLabel => _showHoverLabel;
    public bool clickTriggersExamine => _clickTriggersExamine;
    public bool allowWalkOnClick => _allowWalkOnClick;
}