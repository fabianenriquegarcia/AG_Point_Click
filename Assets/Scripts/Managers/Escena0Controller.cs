using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Experimental.GraphView.GraphView;

public class Escena0Controller : SceneController
{
    [Header("Referencias")]
    [SerializeField] private RectTransform _spark;       // chispa UI (sigue al mouse)
    [SerializeField] private UnityEngine.UI.Image _sparkImage;  // el componente Image de tu Spark
    [SerializeField] private GameObject _rightHint;      // texto/VFX del costado derecho
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private PlayerInput _playerInput;   // tu script, ARRASTRADO desde la escena
    [SerializeField] private CursorManager _cursorManager;

    [Header("Carga")]
    [SerializeField] private float _holdToExplode = 2.5f;  // segundos sosteniendo
    [SerializeField] private float _chargeDecay = 1f;      // qué rápido baja al soltar

    [Header("Salida")]
    [SerializeField, Range(0.5f, 0.95f)] private float _exitZoneX = 0.85f;

    private float _charge;
    private bool _holding;

    private void Start()
    {
        _playerInput.enabled = false;                 // el jugador "no existe" aún
        _cursorManager.SetManualMode(true);           // el cursor "no existe" aún
        _rightHint.SetActive(false);
        ChangePhase(new FaseOscuridad(this));
    }

    // Devuelve TRUE solo en el frame exacto de la explosión
    private bool TickCharge()
    {
        bool isPressed = Mouse.current.leftButton.isPressed;

        if (isPressed)
        {
            if (!_holding)
            {
                _holding = true;
                GameEvents.RaiseChargeStarted();
            }

            _charge = Mathf.Min(_charge + Time.deltaTime / _holdToExplode, 1f);
            GameEvents.RaiseChargeProgress(_charge);

            if (_charge >= 1f)
            {
                _charge = 0f;
                _holding = false;
                GameEvents.RaiseChargeCompleted();
                return true;
            }
        }
        else
        {
            _holding = false;

            if (_charge > 0f)   // decay: si soltás, la carga "exhala"
            {
                _charge = Mathf.Max(_charge - Time.deltaTime * _chargeDecay, 0f);
                GameEvents.RaiseChargeProgress(_charge);
            }
        }

        return false;
    }

    private void FollowMouse(RectTransform ui)
    {
        _spark.position = Mouse.current.position.ReadValue();

        float s = Mathf.Lerp(0.5f, 2.5f, _charge);   // rango más dramático
        _spark.localScale = new Vector3(s, s, 1f);

        // Bonus: la chispa se pone amarilla/altera al cargar
        _sparkImage.color = Color.Lerp(Color.white, new Color(1f, 0.8f, 0.3f), _charge);
    }

    private bool ClickedInExitZone()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return false;
        return Mouse.current.position.ReadValue().x >= Screen.width * _exitZoneX;
    }

    // ================= FASES =================

    private class FaseOscuridad : IScenePhase
    {
        private readonly Escena0Controller _c;
        public FaseOscuridad(Escena0Controller c) => _c = c;

        public void Enter() => _c._spark.gameObject.SetActive(true);

        public void Tick()
        {
            _c.FollowMouse(_c._spark);
            if (_c.TickCharge())
                _c.ChangePhase(new FaseExplosion(_c));
        }

        public void Exit() { }
    }

    private class FaseExplosion : IScenePhase
    {
        private readonly Escena0Controller _c;
        private float _timer;

        public FaseExplosion(Escena0Controller c) => _c = c;

        public void Enter()
        {
            _c._spark.gameObject.SetActive(false);
            Object.Instantiate(_c._playerPrefab, _c._spawnPoint.position, Quaternion.identity);
            GameEvents.RaisePlayerBorn();
            _timer = 1.5f; // el momento "wow", que respire
        }

        public void Tick()
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0f)
                _c.ChangePhase(new FaseSegundaChispa(_c));
        }

        public void Exit() { }
    }

    private class FaseSegundaChispa : IScenePhase
    {
        private readonly Escena0Controller _c;
        public FaseSegundaChispa(Escena0Controller c) => _c = c;

        public void Enter() => _c._spark.gameObject.SetActive(true); // la chispa vuelve: "repetí"

        public void Tick()
        {
            _c.FollowMouse(_c._spark);
            if (_c.TickCharge())
                _c.ChangePhase(new FaseCursorNace(_c));
        }

        public void Exit() { }
    }

    private class FaseCursorNace : IScenePhase
    {
        private readonly Escena0Controller _c;
        private float _timer;

        public FaseCursorNace(Escena0Controller c) => _c = c;

        public void Enter()
        {
            _c._spark.gameObject.SetActive(false);
            GameEvents.RaiseCursorBorn();
            _c._cursorManager.SetManualMode(false);  // nacen las patitas
            _c._playerInput.enabled = true;          // nace el control
            _timer = 2f; // un respiro antes de la señal
        }

        public void Tick()
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0f)
                _c.ChangePhase(new FaseSenalDerecha(_c));
        }

        public void Exit() { }
    }

    private class FaseSenalDerecha : IScenePhase
    {
        private readonly Escena0Controller _c;
        public FaseSenalDerecha(Escena0Controller c) => _c = c;

        public void Enter() => _c._rightHint.SetActive(true);

        public void Tick()
        {
            if (_c.ClickedInExitZone())
                GameEvents.RaiseSceneTransitionRequested("Escena_1");
        }

        public void Exit() => _c._rightHint.SetActive(false);
    }
}
