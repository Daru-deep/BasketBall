using UnityEngine;

public class GameManager : MonoBehaviour
{

    private GameObject goalpoint;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        goalpoint = GameObject.FindWithTag("Goal");
       rb = goalpoint.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
       
    }
}
