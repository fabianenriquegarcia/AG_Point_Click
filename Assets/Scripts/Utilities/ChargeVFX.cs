using UnityEngine;

public class ChargeVFX : MonoBehaviour
{
    [SerializeField] private ParticleSystem _particles;
    [SerializeField] private Light _glow; // opcional: una point light en la chispa
    [SerializeField] private float _maxParticles = 60f;

    private void OnEnable() => GameEvents.OnChargeProgress += Handle;
    private void OnDisable() => GameEvents.OnChargeProgress -= Handle;

    private void Handle(float t)
    {
        var emission = _particles.emission;
        emission.rateOverTime = Mathf.Lerp(5f, _maxParticles, t);

        if (_glow != null)
            _glow.intensity = Mathf.Lerp(0.2f, 2.5f, t);
    }
}
