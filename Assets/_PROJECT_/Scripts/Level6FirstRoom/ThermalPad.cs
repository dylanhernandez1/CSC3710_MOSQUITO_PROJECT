using UnityEngine;
using System.Collections.Generic;

public class ThermalPad : MonoBehaviour
{
    [SerializeField] private int requiredMovements = 6;
    [SerializeField] private float movementDistance = 0.5f;
    [SerializeField] private float maxMovementInterval = 1f;

    private PlayerManager player;
    private Vector3 lastPosition;

    private int lastDirection;
    private int movementCount;
    private float lastMovementTime;

    private HashSet<Collider> playerColliders = new();

    private void OnTriggerEnter(Collider other)
    {
        PlayerManager manager =
            other.GetComponentInParent<PlayerManager>();

        if (manager == null)
            return;

        if (playerColliders.Count == 0)
        {
            player = manager;
            ResetCharge();
        }

        playerColliders.Add(other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!playerColliders.Remove(other))
            return;

        if (playerColliders.Count == 0)
        {
            ResetCharge();
            player = null;
        }
    }

    private void FixedUpdate()
    {
        if (player == null)
            return;

        if (player.CurrentCondition != "thermalcompound")
        {
            ResetCharge();
            return;
        }

        // Reset if the player moves too slowly.
        if (movementCount > 0 &&
            Time.time - lastMovementTime > maxMovementInterval)
        {
            ResetCharge();
        }

        // Detect movement along the pad's local X axis.
        Vector3 movement =
            player.transform.position - lastPosition;

        float horizontalMovement =
            Vector3.Dot(movement, transform.right);

        if (Mathf.Abs(horizontalMovement) < movementDistance)
            return;

        int direction = horizontalMovement > 0 ? 1 : -1;

        lastPosition = player.transform.position;

        // Only count alternating directions.
        if (direction == lastDirection)
            return;

        lastDirection = direction;
        lastMovementTime = Time.time;
        movementCount++;

        Debug.Log("Heat Charge: " + movementCount +
                  "/" + requiredMovements);

        if (movementCount >= requiredMovements)
        {
            player.SetCondition("heated");

            Debug.Log("Thermal activation successful!");

            ResetCharge();
        }
    }

    private void ResetCharge()
    {
        movementCount = 0;
        lastDirection = 0;

        if (player != null)
            lastPosition = player.transform.position;
    }
}