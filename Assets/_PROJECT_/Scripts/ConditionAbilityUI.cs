using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConditionAbilityUI : MonoBehaviour
{
    // Fields

    [Header("References")]
    [SerializeField] private PlayerManager _playerManager;
    [SerializeField] private Image _abilityImage;
    [SerializeField] private TextMeshProUGUI _abilityText;

    [Header("Ability Sprites")]
    [SerializeField] private Sprite _emptyAbilitySprite;
    [SerializeField] private Sprite _spicyAbilitySprite;
    [SerializeField] private Sprite _sleepAbilitySprite;
    [SerializeField] private Sprite _greenPheromoneSprite;

    [Header("Compound Sprites")]
    [SerializeField] private Sprite _heatMaterialSprite;
    [SerializeField] private Sprite _coolMaterialSprite;
    [SerializeField] private Sprite _mixingGelSprite;
    [SerializeField] private Sprite _ThermalCompoundSprite;
    [SerializeField] private Sprite _heatedSprite;


    // Monobehaviour Methods (Awake, Start, Update, ...)

    private void OnEnable()
    {
        if (_playerManager != null)
        {
            _playerManager.OnConditionChanged += UpdateAbilityDisplay;
        }
    }

    private void Start()
    {
        if (_playerManager != null)
        {
            UpdateAbilityDisplay(_playerManager.CurrentCondition);
        }
    }

    private void OnDisable()
    {
        if (_playerManager != null)
        {
            _playerManager.OnConditionChanged -= UpdateAbilityDisplay;
        }
    }

    // Private Methods

    private void UpdateAbilityDisplay(string condition)
    {
        if (_abilityImage == null)
        {
            return;
        }

        string normalizedCondition = condition.ToLowerInvariant();

        _abilityImage.sprite = _emptyAbilitySprite;

        switch (normalizedCondition)
        {
            case "spicy":
                _abilityImage.sprite = _spicyAbilitySprite;
                _abilityText.text = "Spicy";
                break;

            case "sleep":
                _abilityImage.sprite = _sleepAbilitySprite;
                _abilityText.text = "Sleep";
                break;

            case "greenpheromone":
                _abilityImage.sprite = _greenPheromoneSprite;
                _abilityText.text = "Mind Control";
                break;

            case "angry":
                _abilityImage.sprite = _emptyAbilitySprite;
                _abilityText.text = "Default";
                break;

            default:
                _abilityImage.sprite = _emptyAbilitySprite;
                _abilityText.text = "Default";
                break;

            case "heatmaterial":
                _abilityText.text = "Heat Material";
                _abilityImage.sprite = _heatMaterialSprite;
                break;

            case "coolmaterial":
                _abilityText.text = "Cool Material";
                _abilityImage.sprite = _coolMaterialSprite;
                break;

            case "mixinggel":
                _abilityText.text = "Mixing Gel";
                _abilityImage.sprite = _mixingGelSprite;
                break;

            case "thermalcompound":
                _abilityText.text = "Thermal Compound";
                _abilityImage.sprite = _ThermalCompoundSprite;
                break;

            case "heated":
                _abilityText.text = "Heated";
                _abilityImage.sprite = _heatedSprite;
                break;
        }

        _abilityImage.preserveAspect = true;
        _abilityImage.color = Color.white;
    }
}