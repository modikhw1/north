using UnityEngine;
using System.Collections;

/// <summary>
/// Screen effects like fade, flash, shake
/// </summary>
public class ScreenEffects : MonoBehaviour
{
    private static ScreenEffects instance;
    public static ScreenEffects Instance => instance;

    [Header("References")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private Camera mainCamera;

    [Header("Default Settings")]
    [SerializeField] private float defaultFadeDuration = 0.5f;
    [SerializeField] private float defaultShakeDuration = 0.3f;
    [SerializeField] private float defaultShakeIntensity = 0.2f;

    private Vector3 originalCameraPosition;
    private bool isShaking = false;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera != null)
        {
            originalCameraPosition = mainCamera.transform.localPosition;
        }
    }

    // Fade Methods
    public void FadeIn(float duration = -1f)
    {
        if (duration < 0) duration = defaultFadeDuration;
        StartCoroutine(FadeCoroutine(1f, 0f, duration));
    }

    public void FadeOut(float duration = -1f)
    {
        if (duration < 0) duration = defaultFadeDuration;
        StartCoroutine(FadeCoroutine(0f, 1f, duration));
    }

    public void FadeToBlackAndBack(float holdTime = 0.5f, float duration = -1f)
    {
        if (duration < 0) duration = defaultFadeDuration;
        StartCoroutine(FadeToBlackAndBackCoroutine(holdTime, duration));
    }

    private IEnumerator FadeCoroutine(float startAlpha, float endAlpha, float duration)
    {
        if (fadeCanvasGroup == null) yield break;

        fadeCanvasGroup.alpha = startAlpha;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            yield return null;
        }

        fadeCanvasGroup.alpha = endAlpha;
    }

    private IEnumerator FadeToBlackAndBackCoroutine(float holdTime, float duration)
    {
        yield return FadeCoroutine(0f, 1f, duration);
        yield return new WaitForSecondsRealtime(holdTime);
        yield return FadeCoroutine(1f, 0f, duration);
    }

    // Screen Shake Methods
    public void Shake(float duration = -1f, float intensity = -1f)
    {
        if (duration < 0) duration = defaultShakeDuration;
        if (intensity < 0) intensity = defaultShakeIntensity;

        if (!isShaking)
        {
            StartCoroutine(ShakeCoroutine(duration, intensity));
        }
    }

    public void ShakeOnce(float intensity = -1f)
    {
        if (intensity < 0) intensity = defaultShakeIntensity;
        Shake(0.1f, intensity);
    }

    private IEnumerator ShakeCoroutine(float duration, float intensity)
    {
        if (mainCamera == null) yield break;

        isShaking = true;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;

            float currentIntensity = intensity * (1f - timer / duration);
            Vector3 shakeOffset = Random.insideUnitSphere * currentIntensity;
            shakeOffset.z = 0; // Don't shake in Z direction

            mainCamera.transform.localPosition = originalCameraPosition + shakeOffset;

            yield return null;
        }

        mainCamera.transform.localPosition = originalCameraPosition;
        isShaking = false;
    }

    // Flash Methods
    public void Flash(Color color, float duration = 0.1f)
    {
        StartCoroutine(FlashCoroutine(color, duration));
    }

    public void FlashWhite(float duration = 0.1f)
    {
        Flash(Color.white, duration);
    }

    public void FlashRed(float duration = 0.1f)
    {
        Flash(Color.red, duration);
    }

    private IEnumerator FlashCoroutine(Color color, float duration)
    {
        if (fadeCanvasGroup == null) yield break;

        // Store original color if Image component exists
        UnityEngine.UI.Image image = fadeCanvasGroup.GetComponent<UnityEngine.UI.Image>();
        Color originalColor = Color.black;

        if (image != null)
        {
            originalColor = image.color;
            image.color = color;
        }

        fadeCanvasGroup.alpha = 1f;

        yield return new WaitForSecondsRealtime(duration / 2f);

        float timer = 0f;
        float fadeDuration = duration / 2f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
            yield return null;
        }

        fadeCanvasGroup.alpha = 0f;

        if (image != null)
        {
            image.color = originalColor;
        }
    }

    // Slow Motion
    public void SlowMotion(float timeScale, float duration)
    {
        StartCoroutine(SlowMotionCoroutine(timeScale, duration));
    }

    private IEnumerator SlowMotionCoroutine(float targetTimeScale, float duration)
    {
        Time.timeScale = targetTimeScale;
        Time.fixedDeltaTime = 0.02f * targetTimeScale;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
    }

    // Freeze Frame
    public void FreezeFrame(float duration = 0.05f)
    {
        StartCoroutine(FreezeFrameCoroutine(duration));
    }

    private IEnumerator FreezeFrameCoroutine(float duration)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1f;
    }
}
