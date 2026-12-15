using UnityEngine;

public class Level4OnTouch : MonoBehaviour
{
    [SerializeField] private GameObject _handheldBottle;
    [SerializeField] private GameObject _stationBottle;
    [SerializeField] private GameObject _human;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Human"))
        {
            _handheldBottle.SetActive(true);
            _stationBottle.SetActive(false);
            _human.layer = LayerMask.NameToLayer("SkeetVisionMask");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Human"))
        {
            _handheldBottle.SetActive(false);
            _stationBottle.SetActive(true);
            _human.layer = LayerMask.NameToLayer("Human");
        }
    }
}
