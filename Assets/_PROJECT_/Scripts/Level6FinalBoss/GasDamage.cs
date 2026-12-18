using UnityEngine;

public class GasDamage : MonoBehaviour
{
    public SkeetHealth playerHealth;

    public float damagePerSecond = 40f;
    public float range = 10f;
    public float angle = 35f;

    private ParticleSystem gas;

    void Awake()
    {
        gas = GetComponent<ParticleSystem>();
    }

    void LateUpdate()
    {
        if (!gas.isEmitting || playerHealth == null)
            return;

        if (playerHealth.isDefeated)
            return;

        Vector3 direction =
            playerHealth.transform.position - transform.position;

        float distance = direction.magnitude;

        if (distance > range)
            return;

        float playerAngle =
            Vector3.Angle(transform.forward, direction);

        if (playerAngle <= angle)
        {
            playerHealth.TakeDamage(
                damagePerSecond * Time.deltaTime
            );
        }
    }
}