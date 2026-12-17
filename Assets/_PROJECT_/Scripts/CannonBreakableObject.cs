using System.Collections;
using UnityEngine;

public class CannonBreakableObject : MonoBehaviour
{
    // Fields

    private enum CannonShot
    {
        CannonOne,
        CannonTwo,
        CannonThree,
        DeathCannon
    }

    [Header("Cannon Settings")]
    [SerializeField] private CannonShot _destroyedBy;
    [SerializeField] private float _impactDelay = 0.75f;

    [Header("Explosion Effect")]
    [SerializeField] private ParticleSystem _explosionPrefab;
    [SerializeField] private Transform _impactPoint;
    [SerializeField] private float _effectDestroyDelay = 5f;

    private bool _hasBeenHit;

    // Monobehaviour Methods (Awake, Start, Update, ...)

    private void OnEnable()
    {
        SubscribeToCannon();
    }

    private void OnDisable()
    {
        UnsubscribeFromCannon();
    }

    // Private Methods

    private void SubscribeToCannon()
    {
        switch (_destroyedBy)
        {
            case CannonShot.CannonOne:
                CannonManager.CannonOneFired += OnCorrectCannonFired;
                break;

            case CannonShot.CannonTwo:
                CannonManager.CannonTwoFired += OnCorrectCannonFired;
                break;

            case CannonShot.CannonThree:
                CannonManager.CannonThreeFired += OnCorrectCannonFired;
                break;

            case CannonShot.DeathCannon:
                CannonManager.DeathCannonFired += OnCorrectCannonFired;
                break;
        }
    }

    private void UnsubscribeFromCannon()
    {
        CannonManager.CannonOneFired -= OnCorrectCannonFired;
        CannonManager.CannonTwoFired -= OnCorrectCannonFired;
        CannonManager.CannonThreeFired -= OnCorrectCannonFired;
        CannonManager.DeathCannonFired -= OnCorrectCannonFired;
    }

    private void OnCorrectCannonFired()
    {
        if (_hasBeenHit)
        {
            return;
        }

        _hasBeenHit = true;

        StartCoroutine(BreakAfterDelay());
    }

    private IEnumerator BreakAfterDelay()
    {
        yield return new WaitForSeconds(_impactDelay);

        Vector3 impactPosition = _impactPoint != null
            ? _impactPoint.position
            : transform.position;

        if (_explosionPrefab != null)
        {
            ParticleSystem explosion = Instantiate(
                _explosionPrefab,
                impactPosition,
                Quaternion.identity
            );

            Destroy(
                explosion.gameObject,
                _effectDestroyDelay
            );
        }

        Destroy(gameObject);
    }
}