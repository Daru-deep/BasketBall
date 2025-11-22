using UnityEngine;

public class GoalManager : MonoBehaviour
{

    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {


        if (other.gameObject.tag == "Ball")
        {
            Debug.Log("Ç≤Å[ÇÈ");
        }
    }
}
