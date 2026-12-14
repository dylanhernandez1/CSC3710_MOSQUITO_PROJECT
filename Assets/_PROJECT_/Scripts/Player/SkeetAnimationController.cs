using UnityEngine;
using UnityEngine.Playables;

public class SkeetAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Collider playerCollider;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundDistance = 0.5f;
    [SerializeField] private PlayableDirector cutscene;

    // Walking detection
    [SerializeField] private Rigidbody playerRigidbody;
    [SerializeField] private float moveThreshold = 0.1f;

    private void Update()
    {
        // Prevent gameplay animation during Timeline
        if (cutscene != null && cutscene.state == PlayState.Playing)
        {
            animator.SetBool("IsAirborne", false);
            animator.SetBool("IsMoving", false);
            return;
        }

        // Ground detection
        Bounds bounds = playerCollider.bounds;
        float distance = bounds.extents.y + groundDistance;

        bool isGrounded = Physics.Raycast(
            bounds.center,
            Vector3.down,
            distance,
            groundLayer,
            QueryTriggerInteraction.Ignore
        );

        // Debug ray
        Debug.DrawRay(
            bounds.center,
            Vector3.down * distance,
            isGrounded ? Color.green : Color.red,
            0f,
            false
        );

        // Detect horizontal movement
        Vector3 velocity = playerRigidbody.linearVelocity;
        velocity.y = 0f;

        bool isMoving = velocity.magnitude > moveThreshold;

        // Update animation parameters
        animator.SetBool("IsAirborne", !isGrounded);
        animator.SetBool("IsMoving", isMoving);
    }
}