using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Fuentes (una por capa)")]
    [SerializeField] private AudioSource _droneSource;  // loop del charge
    [SerializeField] private AudioSource _sfxSource;    // one-shots
    [SerializeField] private AudioSource _musicSource;  // temas de escena

    [Header("Clips")]
    [SerializeField] private AudioClip _droneLoop;
    [SerializeField] private AudioClip _explosionClip;
    [SerializeField] private AudioClip _genesisTheme;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        GameEvents.OnChargeStarted += HandleChargeStarted;
        GameEvents.OnChargeProgress += HandleChargeProgress;
        GameEvents.OnChargeCompleted += HandleChargeCompleted;
        GameEvents.OnPlayerBorn += HandlePlayerBorn;
        GameEvents.OnCursorBorn += HandleCursorBorn;
    }

    private void OnDisable()
    {
        GameEvents.OnChargeStarted -= HandleChargeStarted;
        GameEvents.OnChargeProgress -= HandleChargeProgress;
        GameEvents.OnChargeCompleted -= HandleChargeCompleted;
        GameEvents.OnPlayerBorn -= HandlePlayerBorn;
        GameEvents.OnCursorBorn -= HandleCursorBorn;
    }

    private void HandleChargeStarted()
    {
        if (!_droneSource.isPlaying)
        {
            _droneSource.clip = _droneLoop;
            _droneSource.Play();
        }
    }

    private void HandleChargeProgress(float t)
    {
        // El drone "respira" con la carga. Al soltar, vuelve bajo.
        _droneSource.pitch = Mathf.Lerp(0.8f, 1.4f, t);
        _droneSource.volume = Mathf.Lerp(0.3f, 1f, t);
    }

    private void HandleChargeCompleted()
    {
        _droneSource.Stop();
        _droneSource.pitch = 1f; // reset para la próxima vez
        _sfxSource.PlayOneShot(_explosionClip);
        _musicSource.clip = _genesisTheme;  // "El Despertar"
        _musicSource.Play();
    }

    private void HandlePlayerBorn() { /* por ahora: nada, el tema ya suena */ }

    private void HandleCursorBorn()
    {
        // Idea para después: acá entra una capa nueva del tema
        // (segunda AudioSource con un pad, volumen 0 -> fade in)
    }
}
