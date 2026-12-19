// UI/HoverLabel.cs
// Singleton de UI que muestra el texto corto de hover flotando sobre un objeto interactuable.
// A diferencia de ThoughtBubble, no se autooculta con un timer: CursorManager lo muestra/oculta
// cuadro a cuadro según si el mouse sigue sobre el objeto.
using TMPro;
using UnityEngine;

public class HoverLabel : MonoBehaviour
{
    public static HoverLabel Instance { get; private set; }

    [SerializeField] private GameObject _panel;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private Vector3 _offset = new Vector3(0, 0.8f, 0);

    private Camera _mainCamera;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        _mainCamera = Camera.main;
        _panel.SetActive(false);
    }

    public void Show(string message, Transform target)
    {
        if (target == null) { Hide(); return; }

        _text.text = message;
        _panel.SetActive(true);
        _panel.transform.position = _mainCamera.WorldToScreenPoint(target.position + _offset);
    }

    public void Hide()
    {
        _panel.SetActive(false);
    }
}