using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    private float playerSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerSpeed = 10f; //f = float
        playerTransform.position = new Vector3 (0f, 0f, -10f);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 movementVec = Vector3.zero;

        if (Keyboard.current.wKey.isPressed) { movementVec.z += 1f; }
        if (Keyboard.current.aKey.isPressed) { movementVec.x -= 1f; }
        if (Keyboard.current.sKey.isPressed){ movementVec.z -= 1f;}
        if (Keyboard.current.dKey.isPressed) { movementVec.x += 1f;}

        print(playerTransform.forward);

        Vector3 movementDir = playerTransform.forward * movementVec.z + playerTransform.right * movementVec.x;

        if (movementVec != Vector3.zero) {playerTransform.position += movementDir.normalized * playerSpeed * Time.deltaTime; }

    }
}
