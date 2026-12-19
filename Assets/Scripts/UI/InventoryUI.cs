// UI/InventoryUI.cs
// Refresca 4 slots visuales del inventario al dispararse OnInventoryChanged.
// Valida al arrancar que la cantidad de slots en pantalla coincida con InventoryManager.MaxSlots
// (que es la fuente única de verdad), para detectar un desincronización en vez de fallar en silencio.
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Image[] _slots = new Image[4];
    [SerializeField] private Sprite _emptyIcon;

    private void Start()
    {
        if (_slots.Length != InventoryManager.Instance.MaxSlots)
        {
            Debug.LogWarning($"[InventoryUI] _slots tiene {_slots.Length} elementos pero InventoryManager permite {InventoryManager.Instance.MaxSlots} — revisar que coincidan.");
        }

        InventoryManager.Instance.OnInventoryChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged -= Refresh;
    }

    private void Refresh()
    {
        var items = InventoryManager.Instance.GetItems();

        for (int i = 0; i < _slots.Length; i++)
        {
            if (i < items.Count)
            {
                _slots[i].sprite = items[i].icon;
                _slots[i].color = Color.white;
            }
            else
            {
                _slots[i].sprite = _emptyIcon;
                _slots[i].color = new Color(1, 1, 1, 0.3f);
            }
        }
    }
}