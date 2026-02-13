using UnityEngine;

public class DeliveryZone : MonoBehaviour
{

    [SerializeField]
    private bool CarryableInZone = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter(Collider other)
    {
        Carryable carryable = other.GetComponent<Carryable>();
        if (carryable != null)
        {
            CarryableInZone = true;
        }
    }
}
