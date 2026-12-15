using UnityEngine;

public class EmergencyDoor : MonoBehaviour
{
    [SerializeField] private Transform leftDoor;
    [SerializeField] private Transform rightDoor;

    [SerializeField] private Vector3 leftOffset =
        new Vector3(-1.5f, 0, 0);

    [SerializeField] private Vector3 rightOffset =
        new Vector3(1.5f, 0, 0);

    [SerializeField] private float openTime = 0.6f;

    private Vector3 leftClosed;
    private Vector3 rightClosed;

    private bool isOpen;
    private float progress;

    private void Awake()
    {
        leftClosed = leftDoor.localPosition;
        rightClosed = rightDoor.localPosition;
    }

    public void Open()
    {
        if (isOpen)
            return;

        isOpen = true;
    }

    private void Update()
    {
        if (!isOpen || progress >= 1f)
            return;

        progress += Time.deltaTime / Mathf.Max(openTime, 0.01f);

        float t = Mathf.Clamp01(progress);

        leftDoor.localPosition = Vector3.Lerp(
            leftClosed, leftClosed + leftOffset, t);

        rightDoor.localPosition = Vector3.Lerp(
            rightClosed, rightClosed + rightOffset, t);
    }
}