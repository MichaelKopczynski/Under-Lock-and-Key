using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{

    [SerializeField] private Transform playerCameraTrans;
    [SerializeField] private Transform objectGrabPointTrans;
    [SerializeField] private LayerMask pickUpLayerMask;
    private GameObject grabbedObject;
    private Transform grabbedObjectTrans;
    private Rigidbody grabbedObjectRB;
     private float pickUpDistance;
    private float lerpSpeed;
    private float throwSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pickUpDistance = 5f;
        lerpSpeed = 5f;
        throwSpeed = 5f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame){
            Grab();
        }
        if (Mouse.current.rightButton.wasPressedThisFrame & grabbedObject != null)
        {
            Throw();
        }
    }

    void FixedUpdate()
    {
        if (grabbedObjectRB != null)
        {
            Vector3 newPosition = Vector3.Lerp(grabbedObjectTrans.position, objectGrabPointTrans.position, Time.deltaTime * lerpSpeed);
            grabbedObjectRB.MovePosition(newPosition);
        }
    }

    void Grab()
    {
        if (Physics.Raycast(playerCameraTrans.position, playerCameraTrans.forward, out RaycastHit raycastHit, pickUpDistance, pickUpLayerMask)){
            grabbedObject = raycastHit.collider.gameObject;
            grabbedObjectTrans = grabbedObject.GetComponent<Transform>();
            grabbedObjectRB = grabbedObject.GetComponent<Rigidbody>();
            grabbedObjectRB.useGravity = false;
            grabbedObjectRB.isKinematic = true;
        }
    }

    void Throw()
    {
        grabbedObjectRB.isKinematic = false;
        grabbedObjectRB.useGravity = true;
        grabbedObjectRB.linearVelocity = playerCameraTrans.forward * throwSpeed;
        grabbedObject = null;
        grabbedObjectRB = null;
        grabbedObjectTrans = null;
    }
}
