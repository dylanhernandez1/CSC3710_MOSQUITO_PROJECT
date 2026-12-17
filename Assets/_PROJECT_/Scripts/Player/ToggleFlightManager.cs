using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class TogglePlayerManager : MonoBehaviour
{
    [SerializeField] CinemachineBrain brain;          // on Main Camera
    [SerializeField] MonoBehaviour noclipScript;      //  noclip script, on Main Camera
    [SerializeField] FlightController flight;         // on the bug
    [SerializeField] PlayerController _controller;


    public static event Action OnPlayerBite;

    // Conditional from absorbed liquid puddles
    private string _cond = "angry";
    public string CurrentCondition => _cond;

    bool noclip;

    [SerializeField] GameObject bloodPreFab;

    public event Action<string> OnConditionChanged;

    private float _lastHitTime;
    private float _debounceTime = 0.5f;
    private float _ragdollTime = 1f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetNoclip(true);
        _lastHitTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {

        if (Keyboard.current.cKey.wasPressedThisFrame)
            SetNoclip(!noclip);

        //if (_ragdolled == true && Time.time > _scheduledUnragdoll)
        //{
        //    Rigidbody rb = GetComponent<Rigidbody>();
        //    if (rb == null)
        //    {
        //        return;
        //    }

        //    _ragdolled = false;
        //    rb.useGravity = false;

        //    Vector3 rotation = transform.eulerAngles;
        //    transform.rotation = Quaternion.Euler(0f, rotation.y, 0f);
        //    rb.constraints = RigidbodyConstraints.FreezeRotationX
        //       | RigidbodyConstraints.FreezeRotationZ;
        //    _controller.enabled = true;

        //}

    }
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log(
        $"Collided with: {collision.gameObject.name}, " +
        $"tag: {collision.gameObject.tag}"
    );

        if (collision.gameObject.CompareTag("Human"))
        {
            if (Time.time - _lastHitTime > _debounceTime)
            {
                _lastHitTime = Time.time;
            }
            else
            {
                return;
            }

            collision.gameObject.GetComponent<BehaviorManager>().SetState(_cond);
            if (bloodPreFab != null)
            {
                Instantiate(bloodPreFab, collision.contacts[0].point, Quaternion.identity);
            }
            OnPlayerBite?.Invoke();
            return;
        }
        else if (collision.gameObject.CompareTag("HumanHand"))
        {
            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb == null)
            {
                return;
            }

            StartRagdoll(_ragdollTime);

        }

        Puddle puddle = collision.gameObject.GetComponent<Puddle>();
        if (puddle != null)
        {
            SetCondition(puddle.GetCondition());
        }
        Debug.Log("Hit " + collision.gameObject.name);
    }

    void SetNoclip(bool on)
    {
        noclip = on;
        brain.enabled = !on;        // Cinemachine lets go of the camera
        noclipScript.enabled = on;  // noclip takes over
        flight.enabled = !on;       // bug stops reacting to mouse/WASD

        // Reset orientation, kill leftover spin
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f); // upright, same facing

        // Flight's CharacterController shouldn't fight the Rigidbody in noclip mode
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = !on;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<EndLevelTrigger>(out var trigger))
        {
            Debug.Log("Hit End level Trigger: " + other.gameObject.name);

            GameManager.Instance.SwitchScenes(trigger.GetNextSceneName());
        }
    }

    public void SetCondition(string newCondition)
    {
        if (_cond == newCondition)
        {
            return;
        }

        _cond = newCondition;

        Debug.Log("Mosquito condition: " + _cond);

        OnConditionChanged?.Invoke(_cond);
    }
    private IEnumerator RecoverAfterDelay(float duration)
    {
        yield return new WaitForSeconds(duration);
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Vector3 rotation = rb.rotation.eulerAngles;
        rb.rotation = Quaternion.Euler(0f, rotation.y, 0f);

        // Preserve any other constraints.
        rb.constraints |= RigidbodyConstraints.FreezeRotationX |
                          RigidbodyConstraints.FreezeRotationZ;

        _controller.enabled = true;
        _recoveryRoutine = null;
    }

    private Coroutine _recoveryRoutine;

    public void StartRagdoll(float duration)
    {
        // If hit again, restart the recovery timer.
        Rigidbody rb = GetComponent<Rigidbody>();
        if (_recoveryRoutine != null)
        {
            StopCoroutine(_recoveryRoutine);
        }

        rb.useGravity = true;

        rb.constraints &= ~(RigidbodyConstraints.FreezeRotationX |
                            RigidbodyConstraints.FreezeRotationZ);

        _controller.enabled = false;

        _recoveryRoutine = StartCoroutine(RecoverAfterDelay(duration));
    }
}
