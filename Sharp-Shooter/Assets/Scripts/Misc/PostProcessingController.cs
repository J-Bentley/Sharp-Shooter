using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PostProcessingController : MonoBehaviour 
{

public static PostProcessingController Instance { get; private set; }
    
    [Header("Explosion Effects")]
    [SerializeField] float bloomPeak;
    [SerializeField] float chromaticPeak;
    [SerializeField] float fadeInDuration;
    [SerializeField] float holdDuration;
    [SerializeField] float fadeOutDuration;

    [Header("Damage Effects")]
    [SerializeField] Color damageVignetteColor;
    [SerializeField] float damageVignetteIntensity;
    [SerializeField] float damageFlashDuration;
    [SerializeField] float damageFadeDuration;
    
    Volume volume;
    DepthOfField depthOfField;
    Bloom bloom;
    ChromaticAberration chromaticAberration;
    Vignette vignette;

    float originalBloom;
    float originalChromatic;
    Color originalVignetteColor;
    float originalVignetteIntensity;

    Coroutine explosionCoroutine;
    Coroutine damageCoroutine;

    void Awake() {
        Instance = this;

        volume = GetComponent<Volume>();

        volume.profile.TryGet(out depthOfField);
        volume.profile.TryGet(out bloom);
        volume.profile.TryGet(out chromaticAberration);
        volume.profile.TryGet(out vignette);

        if (bloom == null || chromaticAberration == null || depthOfField == null || vignette == null) {
            Debug.LogError("Missing post processing override!");
            return;
        }

        originalBloom = bloom.intensity.value;
        originalChromatic = chromaticAberration.intensity.value;
        originalVignetteColor = vignette.color.value;
        originalVignetteIntensity = vignette.intensity.value;

        bloom.active = true;
        chromaticAberration.active = true;

        bloom.intensity.Override(originalBloom);
        chromaticAberration.intensity.Override(originalChromatic);
    }

    public void TriggerExplosionEffect()
    {
        if (bloom == null || chromaticAberration == null)
            return;

        if (explosionCoroutine != null)
            StopCoroutine(explosionCoroutine);

        explosionCoroutine = StartCoroutine(ExplosionEffect());
    }

    IEnumerator ExplosionEffect()
    {
        float startBloom = bloom.intensity.value;
        float startChromatic = chromaticAberration.intensity.value;

        float elapsed = 0f;

        // Fade in
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeInDuration);

            bloom.intensity.Override(Mathf.Lerp(startBloom, bloomPeak, t));
            chromaticAberration.intensity.Override(Mathf.Lerp(startChromatic, chromaticPeak, t));

            yield return null;
        }

        bloom.intensity.Override(bloomPeak);
        chromaticAberration.intensity.Override(chromaticPeak);

        // Hold
        yield return new WaitForSeconds(holdDuration);

        // Fade out
        elapsed = 0f;

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeOutDuration);

            bloom.intensity.Override(Mathf.Lerp(bloomPeak, originalBloom, t));
            chromaticAberration.intensity.Override(Mathf.Lerp(chromaticPeak, originalChromatic, t));

            yield return null;
        }

        bloom.intensity.Override(originalBloom);
        chromaticAberration.intensity.Override(originalChromatic);

        explosionCoroutine = null;
    }

public void TriggerDamageEffect()
{
    if (vignette == null)
        return;

    if (damageCoroutine != null)
        StopCoroutine(damageCoroutine);

    damageCoroutine = StartCoroutine(DamageEffect());
}

IEnumerator DamageEffect()
{
    vignette.active = true;

    vignette.color.Override(damageVignetteColor);
    vignette.intensity.Override(damageVignetteIntensity);

    yield return new WaitForSeconds(damageFlashDuration);

    float elapsed = 0f;

    while (elapsed < damageFadeDuration)
    {
        elapsed += Time.deltaTime;

        float t = Mathf.Clamp01(elapsed / damageFadeDuration);

        vignette.intensity.Override(
            Mathf.Lerp(damageVignetteIntensity, originalVignetteIntensity, t)
        );

        vignette.color.Override(
            Color.Lerp(damageVignetteColor, originalVignetteColor, t)
        );

        yield return null;
    }

    vignette.color.Override(originalVignetteColor);
    vignette.intensity.Override(originalVignetteIntensity);

    damageCoroutine = null;
}

    public void EnableDepthOfField() {
        if (depthOfField != null)
            depthOfField.active = true;
    }

    public void DisableDepthOfField() {
        if (depthOfField != null)
            depthOfField.active = false;
    }

    void OnDestroy() {
    if (Instance == this)
        Instance = null;
    }
}