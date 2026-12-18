using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class CannonManager : MonoBehaviour
{
    [SerializeField] GameObject button;
    [SerializeField] GameObject switchDeath;
    [SerializeField] ParticleSystem _levelOneFire;
    [SerializeField] ParticleSystem _levelTwoFire;
    [SerializeField] ParticleSystem _levelDeathFire;

    [SerializeField] MeshRenderer _indicatorOne;
    [SerializeField] MeshRenderer _indicatorTwo;
    [SerializeField] MeshRenderer _indicatorThree;
    [SerializeField] MeshRenderer _indicatorDeath;
    [SerializeField] Transform gunTip;
    public static UnityAction CannonOneFired;
    public static UnityAction CannonTwoFired;
    public static UnityAction CannonThreeFired;
    public static UnityAction DeathCannonFired;
    [SerializeField] Material onMaterial;

    [Header("Power Level Particles")]
    public ParticleSystem powerLevel1Particles;
    public ParticleSystem powerLevel2Particles;
    public ParticleSystem powerLevel3Particles;

    private int numWires;
    private int powerLevel;
    private bool deathLevel;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        numWires = 0;
        powerLevel = 0;
        deathLevel = false;
    }

    private void OnEnable()
    {
        //PowerSwitch.OnSwitchFlipped += SwitchOutcome;
        //DeathSwitch.OnDeathSwitch += DeathSwitchOutcome;
    }

    private void OnDisable()
    {
        //PowerSwitch.OnSwitchFlipped -= SwitchOutcome;
        //DeathSwitch.OnDeathSwitch -= DeathSwitchOutcome;
    }

    public void OnCannonFire()
    {
        if (deathLevel == false)
        {
            switch (powerLevel)
            {
                case 0:

                    break;
                case 1:
                    _levelOneFire.Play();
                    CannonOneFired?.Invoke();
                    break;
                case 2:
                    _levelTwoFire.Play();
                    CannonTwoFired?.Invoke();
                    break;
                default:
                    break;
            }
        }

        if (deathLevel == true)
        {
            _levelDeathFire.Play();
            DeathCannonFired?.Invoke();
        }
    }

    public void SwitchOutcome()
    {
        switch (numWires)
        {
            case 0:
                numWires += 1;
                _indicatorOne.material = onMaterial;
                _indicatorTwo.material = onMaterial;
                _indicatorThree.material = onMaterial;
                _indicatorDeath.material = onMaterial;
                powerLevel += 1;
                powerLevel1Particles?.gameObject.SetActive(true);
                powerLevel2Particles?.gameObject.SetActive(true);
                powerLevel3Particles?.gameObject.SetActive(true);
                break;
            case 1:
                numWires += 1;
                _indicatorTwo.material = onMaterial;
                break;
            case 2:
                numWires += 1;
                _indicatorThree.material = onMaterial;
                powerLevel += 1;
                break;
            case 3:
                numWires += 1;
                break;
            default:
                break;
        }
    }

    private void DeathSwitchOutcome()
    {
        deathLevel = true;
        _indicatorDeath.material = onMaterial;
    }


    // Update is called once per frame
    void Update()
    {

    }
}
