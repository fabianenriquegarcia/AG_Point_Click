using UnityEngine;
using UnityEngine.InputSystem;

public class Escena0Controller : SceneController
{
    [Header("Referencias")]
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private RectTransform _spark;
    [SerializeField] private UnityEngine.UI.Image _sparkImage;
    [SerializeField] private GameObject _rightHint;
    [SerializeField] private GameObject _playerContainer; // Arrastrá Thing_Container acá
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private CursorManager _cursorManager;

    [Header("Carga")]
    [SerializeField] private float _holdToExplode = 2.5f;
    [SerializeField] private float _chargeDecay = 1f;

    //[Header("Salida")]
    //[SerializeField, Range(0.5f, 0.95f)] private float _exitZoneX = 0.85f;

    private float _charge;
    private bool _holding;

    private void Start()
    {
        _playerContainer.SetActive(false);            // Empieza apagado en la oscuridad
        _playerInput.enabled = false;
        _cursorManager.SetManualMode(true);
        _rightHint.SetActive(false);
        ChangePhase(new FaseOscuridad(this));
    }

    private Vector2 GetMouseWorldPos()
    {
        return _mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
    }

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

            if (_charge > 0f)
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

        float s = Mathf.Lerp(0.5f, 2.5f, _charge);
        _spark.localScale = new Vector3(s, s, 1f);

        _sparkImage.color = Color.Lerp(Color.white, new Color(1f, 0.8f, 0.3f), _charge);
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
            {
                // EXPLOSIÓN 1: Sobre el puntero/chispa
                GameEvents.RaiseExplosionRequested(_c.GetMouseWorldPos());
                _c.ChangePhase(new FaseExplosion(_c));
            }
        }

        public void Exit() { }
    }

    private class FaseExplosion : IScenePhase
    {
        private readonly Escena0Controller _c;
        private float _timer;
        private bool _playerSpawned;

        public FaseExplosion(Escena0Controller c) => _c = c;

        public void Enter()
        {
            _c._spark.gameObject.SetActive(false);

            // EXPLOSIÓN 2: Sobre SpawnPoint antes de aparecer el player
            GameEvents.RaiseExplosionRequested(_c._spawnPoint.position);
            _timer = 0.35f; // Breve instante para que se vea el impacto antes de aparecer
        }

        public void Tick()
        {
            _timer -= Time.deltaTime;

            if (!_playerSpawned && _timer <= 0f)
            {
                _playerSpawned = true;
                _c._playerContainer.transform.position = _c._spawnPoint.position;
                _c._playerContainer.SetActive(true);
                GameEvents.RaisePlayerBorn();
                _timer = 1.5f; // El momento "wow", que respire
            }
            else if (_playerSpawned && _timer <= 0f)
            {
                _c.ChangePhase(new FaseSegundaChispa(_c));
            }
        }

        public void Exit() { }
    }

    private class FaseSegundaChispa : IScenePhase
    {
        private readonly Escena0Controller _c;
        public FaseSegundaChispa(Escena0Controller c) => _c = c;

        public void Enter() => _c._spark.gameObject.SetActive(true);

        public void Tick()
        {
            _c.FollowMouse(_c._spark);
            if (_c.TickCharge())
            {
                // EXPLOSIÓN 3: Sobre el puntero para dar paso a las patitas
                GameEvents.RaiseExplosionRequested(_c.GetMouseWorldPos());
                _c.ChangePhase(new FaseCursorNace(_c));
            }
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
            _c._cursorManager.SetManualMode(false);
            _c._playerInput.enabled = true;
            _timer = 2f;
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
            // Ahora esperamos a que el personaje camine y toque ExitZone
        }

        public void Exit() => _c._rightHint.SetActive(false);
    }
}
