using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class CameraManager : MonoBehaviour
{

    private GameObject mainCamera;
    private GameObject playerObject;
    public float rotateSpeed;
    public float moveSpeed = 0.1f;

    [SerializeField] private float minY = -30f; // 下限角度
    [SerializeField] private float maxY = 60f;  // 上限角度

    private float yaw;   // 左右角度
    private float pitch; // 上下角度



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //カーソルをロック
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        mainCamera = GameObject.Find("MainCamera") ;
        Vector3 angle = mainCamera.transform.eulerAngles;
        yaw = angle.y;
        pitch = angle.x;

        playerObject = GameObject.Find("Player");



        if ( mainCamera == null||playerObject == null)
        {
            Debug.LogError("mainCamera or player is null");
        }
    }

    // Update is called once per frame
    void Update()
    {
        ControllePlayer();
        RotateCamera();
        EscapeKey();
        mainCamera.transform.position = playerObject.transform.position;

    }

    void EscapeKey()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            if(Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        } else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }



    private void ControllePlayer()
    {
        if (Input.GetKey(KeyCode.W))
        {
            playerObject.transform.Translate(Vector3.forward * moveSpeed, Space.Self);
        }
        if (Input.GetKey(KeyCode.S))
        {
            playerObject.transform.Translate(Vector3.back * moveSpeed, Space.Self);
        }
        if (Input.GetKey(KeyCode.D))
        {
            playerObject.transform.Translate(Vector3.right * moveSpeed, Space.Self);
        }
        if (Input.GetKey(KeyCode.A))
        {
            playerObject.transform.Translate(Vector3.left * moveSpeed, Space.Self);
        }
    }

    private void RotateCamera()
    {
        float mouseX = Input.GetAxis("Mouse X") * rotateSpeed;
        float mouseY = Input.GetAxis("Mouse Y") * rotateSpeed;

        yaw += mouseX;
        pitch += mouseY;
        pitch = Mathf.Clamp(pitch, minY, maxY);

        Quaternion rotation = Quaternion.Euler(pitch*-1, yaw, 0);
        Quaternion playerrotation = Quaternion.Euler(0, yaw, 0);
        mainCamera.transform.rotation = rotation;
        playerObject.transform.rotation = playerrotation;



    }
}
