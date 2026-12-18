using UnityEngine;
using UnityEngine.UI;

public class BossHealthUI : MonoBehaviour
{
    public BossHealth bossHealth;
    public Slider healthBar;

    void Update()
    {
        healthBar.maxValue = bossHealth.maxHealth;
        healthBar.value = bossHealth.currentHealth;
    }
}