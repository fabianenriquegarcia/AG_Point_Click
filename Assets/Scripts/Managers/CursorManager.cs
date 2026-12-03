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

    private Camera _mainCamera;
    private Vector2 _mousePos;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }

        Instance = this;
        DontDestroyOnLoad(gameObject); // <-- ESTA LÍNEA hace que viaje a Escena_1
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
            return;
        }

        // 1. Posición del mouse en pantalla
        _mousePos = Mouse.current.position.ReadValue();

        // 2. Movemos el contenedor (las patitas van exactamente al mouse)
        _cursorMain.position = _mousePos;

        // 3. Posicionamos los secundarios relativos a las patitas
        _cursorLeft.position = _mousePos + (Vector2) _leftOffset; // acá me dijo Vector3 pero daba error
        _cursorRight.position = _mousePos + (Vector2) _rightOffset;
        _cursorArrow.position = _mousePos;

        // Combinamos solo las capas que le importan al cursor (Transición + Interactuable)
        LayerMask cursorMask = _transitionLayer | _interactableLayer;

       
        // 4. Raycast en el mundo para saber qué hay abajo
        // así siempre agarra la cámara activa de la escena actual):
        if (Camera.main == null) return;
        RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(_mousePos), Vector2.zero, Mathf.Infinity, cursorMask);  // Ahora el Raycast ignora Walkable_Area por completo

        ResetCursors();

        if (hit.collider != null)
        {
            // ¿Es una zona de transición (portal/borde)?
            if ((_transitionLayer.value & (1 << hit.collider.gameObject.layer)) != 0)
            {
                ShowCursor(_cursorArrow);
            }
            // ¿Es interactuable?
            else if ((_interactableLayer.value & (1 << hit.collider.gameObject.layer)) != 0)
            {
                ShowCursor(_cursorMain);
                _cursorLeft.gameObject.SetActive(true);
                _cursorRight.gameObject.SetActive(true);
            }
        }
        else
        {
            // Suelo normal: solo patitas
            ShowCursor(_cursorMain);
        }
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