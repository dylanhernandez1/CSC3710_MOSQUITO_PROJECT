using System.Collections;
using UnityEngine;

public class SpaceTransition : MonoBehaviour
{
    // Fields

    // Fields

    [Header("Skyboxes")]
    [SerializeField] private Material _spaceSkybox;

    private Material _defaultSkybox;

    [Header("Environment Objects")]
    [SerializeField] private GameObject[] _launchEnvironment;
    [SerializeField] private GameObject[] _spaceEnvironment;

    [Header("UI")]
    [SerializeField] private CanvasGroup _fadeCanvasGroup;
    [SerializeField] private float _fadeDuration = 0.35f;

    private bool _hasTransitioned;

    // Monobehaviour Methods (Awake, Start, Update, ...)

    private void Start()
    {
        _defaultSkybox = RenderSettings.skybox;

        foreach (GameObject spaceObject in _spaceEnvironment)
        {
            spaceObject.SetActive(false);
        }

        if (_fadeCanvasGroup != null)
        {
            _fadeCanvasGroup.alpha = 0f;
        }
    }

    // Public Methods

    public void SwitchToSpace()
    {
        if (_hasTransitioned)
        {
            return;
        }

        _hasTransitioned = true;

        StartCoroutine(SwitchToSpaceRoutine());
    }

    // Private Methods

    private IEnumerator SwitchToSpaceRoutine()
    {
        yield return Fade(1f);

        RenderSettings.skybox = _spaceSkybox;
        DynamicGI.UpdateEnvironment();

        foreach (GameObject launchObject in _launchEnvironment)
        {
            launchObject.SetActive(false);
        }

        foreach (GameObject spaceObject in _spaceEnvironment)
        {
            spaceObject.SetActive(true);
        }

        yield return Fade(0f);
    }

    private IEnumerator Fade(float targetAlpha)
    {
        if (_fadeCanvasGroup == null)
        {
            yield break;
        }

        float startAlpha = _fadeCanvasGroup.alpha;
        float elapsedTime = 0f;

        while (elapsedTime < _fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            _fadeCanvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsedTime / _fadeDuration
            );

            yield return null;
        }

        _fadeCanvasGroup.alpha = targetAlpha;
    }
}