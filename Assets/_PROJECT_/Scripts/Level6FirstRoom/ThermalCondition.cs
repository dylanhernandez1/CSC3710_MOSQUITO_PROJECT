using UnityEngine;

public class ThermalCondition : MonoBehaviour
{
    [SerializeField] private float heatDuration = 20f;

    private PlayerManager player;
    private float remainingHeat;

    public float HeatPercentage =>
        Mathf.Clamp01(remainingHeat / heatDuration) * 100f;

    private void Awake()
    {
        player = GetComponent<PlayerManager>();
    }

    private void OnEnable()
    {
        player.OnConditionChanged += HandleConditionChanged;
        HandleConditionChanged(player.CurrentCondition);
    }

    private void OnDisable()
    {
        player.OnConditionChanged -= HandleConditionChanged;
    }

    private void HandleConditionChanged(string condition)
    {
        if (condition == "heated")
        {
            remainingHeat = heatDuration;
        }
        else
        {
            remainingHeat = 0f;
        }
    }

    private void Update()
    {
        if (player.CurrentCondition != "heated")
            return;

        remainingHeat -= Time.deltaTime;

        if (remainingHeat <= 0f)
        {
            player.SetCondition("thermalcompound");

            Debug.Log("Skeet has cooled down!");
        }
    }
}