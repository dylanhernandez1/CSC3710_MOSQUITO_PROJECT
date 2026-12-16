using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SwitchManager : MonoBehaviour
{
    // Fields

    private float _rotation;
    private Transform _transform;
    private bool _isWaiting;

    [Header("Default Switch Result")]
    [SerializeField] private GameObject _thingTurningOff;

    [Header("Allowed Switch Flippers")]
    [SerializeField] private GameObject _switchFlipper;
    [SerializeField]
    private List<GameObject> _additionalSwitchFlippers =
        new();

    [Header("Additional Results")]
    [SerializeField] private UnityEvent _onSwitchFlipped;

    // Properties

    private bool _hasBeenFlipped;

    // Events / Delegates

    public static event Action OnSwitchFlipped;

    // Monobehaviour Methods (Awake, Start, Update, ...)

    private void Start()
    {
        _transform = transform;
        _rotation = _transform.rotation.z;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_isWaiting || !CanFlipSwitch(collision.collider))
        {
            return;
        }

        SwitchFlip();
        StartCoroutine(WaitAndRun());
    }

    // Public Methods

    public void SwitchFlip()
    {
        if (_hasBeenFlipped)
        {
            return;
        }

        _hasBeenFlipped = true;

        transform.Rotate(0f, 0f, 90f);
        _rotation = -_rotation;

        if (_thingTurningOff != null)
        {
            _thingTurningOff.SetActive(
                !_thingTurningOff.activeSelf
            );
        }

        OnSwitchFlipped?.Invoke();
        _onSwitchFlipped?.Invoke();

        Debug.Log("Switch flipped: " + gameObject.name);
    }

    // Private Methods

    private bool CanFlipSwitch(Collider possibleFlipper)
    {
        if (MatchesFlipper(_switchFlipper, possibleFlipper))
        {
            return true;
        }

        foreach (GameObject flipper in _additionalSwitchFlippers)
        {
            if (MatchesFlipper(flipper, possibleFlipper))
            {
                return true;
            }
        }

        return false;
    }

    private bool MatchesFlipper(
        GameObject allowedFlipper,
        Collider possibleFlipper
    )
    {
        if (allowedFlipper == null)
        {
            return false;
        }

        return possibleFlipper.gameObject == allowedFlipper ||
               possibleFlipper.transform.IsChildOf(
                   allowedFlipper.transform
               );
    }

    private IEnumerator WaitAndRun()
    {
        _isWaiting = true;

        yield return new WaitForSeconds(2f);

        _isWaiting = false;
    }
}