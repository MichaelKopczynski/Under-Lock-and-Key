using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private Transform cameraTrans;
    [SerializeField] private Transform playerTrans;
    private float sensX = 0.1f;
    private float sensY = 0.1f;
    private  float xRotation;
    private float yRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        //mouse input
        float mouseX = mouseDelta.x  * sensX;
        float mouseY = mouseDelta.y  * sensY;

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        //rotate camera AND player (player only around y)
        cameraTrans.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        playerTrans.rotation = Quaternion.Euler(0, yRotation, 0);

    }
}
