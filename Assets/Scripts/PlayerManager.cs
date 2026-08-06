using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Rigidbody playerRB;
    private float playerSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerSpeed = 2f; //f = float
        //playerTransform.position = new Vector3 (0f, 0f, -10f);
    }

    void FixedUpdate()
    {
        Vector3 movementVec = Vector3.zero;

        if (Keyboard.current.wKey.isPressed) { movementVec.z += 1f; }
        if (Keyboard.current.aKey.isPressed) { movementVec.x -= 1f; }
        if (Keyboard.current.sKey.isPressed){ movementVec.z -= 1f;}
        if (Keyboard.current.dKey.isPressed) { movementVec.x += 1f;}

        Vector3 movementDir = playerTransform.forward * movementVec.z + playerTransform.right * movementVec.x;
        Vector3 targetVel = movementDir.normalized * playerSpeed;

        playerRB.linearVelocity = new Vector3 (targetVel.x, playerRB.linearVelocity.y, targetVel.z);

    }
}
