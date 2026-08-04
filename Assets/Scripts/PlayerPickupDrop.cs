using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{

    [SerializeField] private Transform playerCameraTrans;
    [SerializeField] private Transform objectGrabPointTrans;
    [SerializeField] private LayerMask pickUpLayerMask;
    [SerializeField] private Material outlineShader;

    private GameObject viewedObject; // --- object currently being pointed to by the camera ---
    private MeshRenderer viewedObjectMesh;
    private GameObject grabbedObject; // --- object currently being held by the player ---
    private Transform grabbedObjectTrans;
    private Rigidbody grabbedObjectRB;

     private float pickUpDistance; //distance at which you can pickup an item
    private float lerpSpeed; //speed for item lerping to your camera
    private float throwSpeed; //velocity for which you throw a held object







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
        //TODO: looking from one object to another keeps prior object highlighted, holding item 
        if ( viewedObject == null & Physics.Raycast(playerCameraTrans.position, playerCameraTrans.forward, out RaycastHit raycastHit, pickUpDistance, pickUpLayerMask))
        {
            viewedObject = raycastHit.collider.gameObject;
            HighlightObject();
        } 
        else if (viewedObject != null & !Physics.Raycast(playerCameraTrans.position, playerCameraTrans.forward, out raycastHit, pickUpDistance, pickUpLayerMask))
        {
            noViewedObject();
        }

        if (Mouse.current.leftButton.wasPressedThisFrame & grabbedObject == null){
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
            Quaternion newRotation = Quaternion.Lerp(grabbedObjectTrans.rotation, Quaternion.identity, Time.deltaTime * lerpSpeed);
            grabbedObjectRB.MoveRotation(newRotation);
        }
    }

    void HighlightObject()
    {
        //add outline shader
        viewedObjectMesh = viewedObject.GetComponent<MeshRenderer>();
        Material[] currMats = viewedObjectMesh.sharedMaterials;
        Material[] newMats = new Material[currMats.Length + 1];
        for (int i = 0; i < currMats.Length; i++)
        {
            newMats[i] = currMats[i];
        }
        newMats[newMats.Length-1] = outlineShader;
        viewedObjectMesh.sharedMaterials = newMats;
    }

    void noViewedObject()
    {
        //remove outline shader
        Material[] currMats = viewedObjectMesh.sharedMaterials;
        Material[] newMats = new Material[currMats.Length - 1];
        for (int i = 0; i < newMats.Length; i++)
        {
            newMats[i] = currMats[i];
        }
        viewedObjectMesh.sharedMaterials = newMats;
        viewedObject = null;
        viewedObjectMesh = null;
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
        //grabbedObjectRB.linearVelocity = playerCameraTrans.forward * throwSpeed;
        grabbedObject = null;
        grabbedObjectRB = null;
        grabbedObjectTrans = null;
    }
}
