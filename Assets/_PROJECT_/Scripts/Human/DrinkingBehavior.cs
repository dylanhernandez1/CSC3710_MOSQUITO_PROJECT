using UnityEngine;

public class DrinkingBehavior : MonoBehaviour
{
    private BehaviorManager _manager;

    [SerializeField] private float drinkTime = 10f;
    [SerializeField] private GameObject bottle;
    [SerializeField] private string trigger = "StartDrinking";
    [SerializeField] private GameObject level2VendingMachine;
    [SerializeField] private GameObject level2FakeVial;
    [SerializeField] private GameObject level2RealVial;
    [SerializeField] private Transform level2DrinkingPos;

    [SerializeField] private float vendingTiltAmount = 3f; // degrees
    [SerializeField] private float vendingTiltSpeed = 4f;

    private Quaternion vendingStartRotation;
    private float tiltSeed;

    private float curTime;
    private bool debounce = false;
    private Animator _animator;

    private Transform _originalHumanLocation;

    private Vector3 _originalPosition;
    private Quaternion _originalRotation;

    private void Awake()
    {
        curTime = drinkTime;
        _manager = GetComponent<BehaviorManager>();
        _animator = GetComponent<Animator>();
        if (level2VendingMachine != null)
        {
            vendingStartRotation = level2VendingMachine.transform.localRotation;
        }
        tiltSeed = Random.value * 100f;
        _originalPosition = transform.position;
        _originalRotation = transform.rotation;
    }

    // Update is called once per frame
    public void Drink()
    {
        _manager.humanManager.uIManager.SetActionBubbleContent("<sprite=7>");
        if (level2VendingMachine != null)
        {
            TiltVendingMachine();
        }

        if (debounce == false)
        {
            debounce = true;
            _animator.SetTrigger(trigger);
            if (level2FakeVial != null)
                level2FakeVial.SetActive(false);

            if (level2RealVial != null)
                level2RealVial.SetActive(true);

            if (level2DrinkingPos != null)
            {
                transform.position = level2DrinkingPos.position;
                transform.rotation = level2DrinkingPos.rotation;
            }
        }

        if (curTime <= 0)
        {
            curTime = drinkTime;
            gameObject.GetComponent<BehaviorManager>().SetState("default");
            if (level2VendingMachine != null)
            {
                level2VendingMachine.transform.localRotation = vendingStartRotation;
            }
            debounce = false;
            transform.position = _originalPosition;
            transform.rotation = _originalRotation;
            Debug.Log("DRINKING RESET due to curtime");
        } else
        {
            curTime -= Time.deltaTime;
            AnimatorStateInfo state = _animator.GetCurrentAnimatorStateInfo(0);
            if (state.IsName("Base Layer.WalkBlendTree") && !_animator.IsInTransition(0))
            {
                _animator.SetTrigger(trigger);
            }
        }
    }
    private void TiltVendingMachine()
    {
        float tilt = Mathf.Sin((Time.time + tiltSeed) * vendingTiltSpeed)
                     * vendingTiltAmount;

        level2VendingMachine.transform.localRotation =
            vendingStartRotation * Quaternion.Euler(0f, 0f, tilt);
    }
}
