// Interaction/CursorType.cs
// Identifica un tipo de cursor (Patitas, Engranaje, Ojito, Flecha, etc.) como asset reusable.
// No tiene lógica: CursorManager lo mapea a su RectTransform real en la escena.
using UnityEngine;

[CreateAssetMenu(fileName = "NuevoCursorType", menuName = "Aventura/Cursor Type")]
public class CursorType : ScriptableObject
{
    public string displayName;
}