using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SkeetVisionManager : MonoBehaviour
{
    [SerializeField] private Material compositeMaterial;

    [SerializeField, Range(0f, 1f)]
    private float intensity;

    [Header("Settings")]
    [SerializeField] private float fadeDuration = 1;
    [SerializeField] private AnimationCurve fadeInCurve;
    private bool hasSkeetVisionActive = false;
    private bool inTransition = false;
    public bool shouldSkeetVisionBeActive = false;

    private InputAction toggleSkeetVision;

    private static readonly int IntensityId = Shader.PropertyToID("_Intensity");

    void Awake()
    {
        toggleSkeetVision = InputSystem.actions["SkeetVision"];
    }

    private void Update()
    {
        compositeMaterial.SetFloat(IntensityId, intensity);

        if (inTransition)
            return;

        // Check for skeet vision action
        if (toggleSkeetVision.WasPressedThisFrame())
        {
            shouldSkeetVisionBeActive = !shouldSkeetVisionBeActive;
        }

        if (hasSkeetVisionActive != shouldSkeetVisionBeActive)
        {
            if (shouldSkeetVisionBeActive)
                StartCoroutine(FadeInSkeetVision(fadeDuration));
            else
                StartCoroutine(FadeOutSkeetVision(fadeDuration));
        }
    }

    IEnumerator FadeInSkeetVision(float duration)
    {
        inTransition = true;
        float elapsedTime = 0;

        while (elapsedTime <= duration)
        {
            intensity = fadeInCurve.Evaluate(elapsedTime / duration);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        inTransition = false;
        hasSkeetVisionActive = true;

        intensity = 1f;
    }

    IEnumerator FadeOutSkeetVision(float duration)
    {
        inTransition = true;
        float elapsedTime = 0;

        while (elapsedTime <= duration)
        {
            intensity = 1 - fadeInCurve.Evaluate(elapsedTime / duration);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        inTransition = false;
        hasSkeetVisionActive = false;

        intensity = 0f;
    }
}
