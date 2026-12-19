// Managers/CursorManager.cs
// Singleton (persiste entre escenas) que reemplaza el cursor del sistema por sprites propios.
// Decide qué mostrar según la capa bajo el mouse y, si es interactuable, según el InteractionProfile
// del objeto (si no tiene perfil asignado, mantiene el comportamiento histórico de mostrar
// engranaje+ojito juntos, para no romper objetos existentes).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CursorManager : MonoBehaviour
{
    public static CursorManager Instance { get; private set; }

    [Header("Cursores")]
    [SerializeField] private RectTransform _cursorMain;   // Patitas
    [SerializeField] private RectTransform _cursorLeft;   // Engranaje (click izq)
    [SerializeField] private RectTransform _cursorRight;  // Ojo (click der)
    [SerializeField] private RectTransform _cursorArrow;  // Flecha (transición)

    [Header("Offsets desde el centro de las patas")]
    [SerializeField] private Vector2 _leftOffset = new Vector2(-24, 16);
    [SerializeField] private Vector2 _rightOffset = new Vector2(24, 16);

    [Header("Layers")]
    [SerializeField] private LayerMask _interactableLayer;
    [SerializeField] private LayerMask _transitionLayer;  // Nueva capa para bordes/portales

    [System.Serializable]
    private struct CursorBinding
    {
        public CursorType type;
        public RectTransform transform;
    }

    [Header("Tabla de equivalencias: CursorType -> cursor real de la escena")]
    [SerializeField] private List<CursorBinding> _cursorBindings = new List<CursorBinding>();

    private Camera _mainCamera;
    private Vector2 _mousePos;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }

        Instance = this;
        DontDestroyOnLoad(gameObject); // <-- ESTA LíNEA hace que viaje a Escena_1
        Cursor.visible = false;
        _mainCamera = Camera.main;
    }

    // 2.a. Nuevo campo
    [SerializeField] private bool _manualMode;
    // 3.a. Al inicio del Update: si es manual, no decida nada

    private void Update()
    {
        if (_manualMode)
        {
            ResetCursors();
            HoverLabel.Instance?.Hide();
            return;
        }

        // 1. Posición del mouse en pantalla
        _mousePos = Mouse.current.position.ReadValue();

        // 2. Movemos el contenedor (las patitas van exactamente al mouse)
        _cursorMain.position = _mousePos;

        // 3. Posicionamos los secundarios relativos a las patitas
        _cursorLeft.position = _mousePos + (Vector2) _leftOffset; // aca me dijo Vector3 pero daba error
        _cursorRight.position = _mousePos + (Vector2) _rightOffset;
        _cursorArrow.position = _mousePos;

        // Combinamos solo las capas que le importan al cursor (Transición + Interactuable)
        LayerMask cursorMask = _transitionLayer | _interactableLayer;

       
        // 4. Raycast en el mundo para saber qué hay abajo
        // así siempre agarra la cámara activa de la escena actual):
        if (Camera.main == null) return;
        RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(_mousePos), Vector2.zero, Mathf.Infinity, cursorMask);  // Ahora el Raycast ignora Walkable_Area por completo

        ResetCursors();
        HoverLabel.Instance?.Hide();

        if (hit.collider != null)
        {
            // Es una zona de transición (portal/borde)?
            if ((_transitionLayer.value & (1 << hit.collider.gameObject.layer)) != 0)
            {
                ShowCursor(_cursorArrow);
            }
            // Es interactuable?
            else if ((_interactableLayer.value & (1 << hit.collider.gameObject.layer)) != 0)
            {
                HandleInteractableHover(hit.collider);
            }
        }
        else
        {
            // Suelo normal: solo patitas
            ShowCursor(_cursorMain);
        }
    }

    private void HandleInteractableHover(Collider2D hitCollider)
    {
        Interactable interactable = hitCollider.GetComponent<Interactable>();
        InteractionProfile profile = interactable != null ? interactable.profile : null;

        if (profile == null)
        {
            // Sin perfil asignado: comportamiento histórico, no romper objetos existentes.
            ShowCursor(_cursorMain);
            _cursorLeft.gameObject.SetActive(true);
            _cursorRight.gameObject.SetActive(true);
            return;
        }

        RectTransform profileCursor = FindCursorTransform(profile.hoverCursor);
        if (profileCursor != null)
        {
            // El perfil define un cursor propio: lo reemplaza, no convive con las patitas.
            profileCursor.gameObject.SetActive(true);
        }
        else
        {
            // El perfil no define cursor (ej. "solo informativo"): se queda en patitas.
            ShowCursor(_cursorMain);
        }

        if (profile.showHoverLabel)
        {
            HoverLabel.Instance?.Show(interactable.hoverLabelText, interactable.transform);
        }
    }

    private RectTransform FindCursorTransform(CursorType type)
    {
        if (type == null) return null;

        foreach (var binding in _cursorBindings)
        {
            if (binding.type == type) return binding.transform;
        }
        return null;
    }

    private void ResetCursors()
    {
        _cursorMain.gameObject.SetActive(false);
        _cursorLeft.gameObject.SetActive(false);
        _cursorRight.gameObject.SetActive(false);
        _cursorArrow.gameObject.SetActive(false);
    }

    private void ShowCursor(RectTransform cursor)
    {
        cursor.gameObject.SetActive(true);
    }

    // 4.a. Método público para que las escenas controlen
    public void SetManualMode(bool value)
    {
        _manualMode = value;
    }

    private void OnDestroy()
    {
        Cursor.visible = true; // Restaurar al salir
    }
}