using UnityEngine;

public class PickUpSystem : MonoBehaviour
{

    public float pickupRange;     // 拾える距離
    public Transform holdPoint;        // 持つ位置（カメラの前にEmptyを置いて指定）
    public float power;
    private GameObject heldObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        


    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (heldObject == null)
            {
                TryPickup();
                Debug.Log("TryPickUP");
            }
            else
            {
                Drop(false);
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            if (heldObject != null)
            {
                Drop(true);
            }
        }
    }

    // Update is called once per frame
    void TryPickup()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, pickupRange))
        {
            if (hit.collider.CompareTag("Ball")) // ボールに "Ball" タグを付ける
            {
                Debug.Log("hit.Ball");
                heldObject = hit.collider.gameObject;
                heldObject.GetComponent<Rigidbody>().isKinematic = true;
                heldObject.transform.SetParent(holdPoint);
                heldObject.transform.localPosition = Vector3.zero;
            }
        }
    }

    void Drop(bool throwIt)
    {
        Rigidbody rb = heldObject.GetComponent<Rigidbody>();
        if (throwIt)
        {
            rb.isKinematic = false;
            rb.AddForce(Camera.main.transform.forward * power, ForceMode.Impulse);
        }
        rb.isKinematic = false;
        heldObject.transform.SetParent(null);
        heldObject = null;
        
    }

}
