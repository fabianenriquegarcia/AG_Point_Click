// Interaction/Pickable.cs
// Objeto que se puede levantar y pasa al inventario; si está lleno, avisa con un texto configurable.
using UnityEngine;

public class Pickable : Interactable
{
    [SerializeField] private ItemSO _itemData;
    [SerializeField] private string _inventoryFullText = "No puedo cargar mas cosas";

    public override void Interact()
    {
        if (_itemData == null) return;

        bool added = InventoryManager.Instance.AddItem(_itemData);

        if (added)
        {
            Destroy(gameObject); // desaparece de la escena
        }
        else
        {
            ThoughtBubble.Instance?.Show(_inventoryFullText);
        }
    }
}