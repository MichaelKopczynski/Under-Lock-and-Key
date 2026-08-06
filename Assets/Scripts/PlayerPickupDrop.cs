using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class NewMonoBehaviourScript : MonoBehaviour
{

    [SerializeField] private Transform playerCameraTrans;
    [SerializeField] private Transform objectGrabPointTrans;
    [SerializeField] private LayerMask pickUpLayerMask;
    [SerializeField] private LayerMask interactableLayerMask;
    [SerializeField] private Material outlineShader;

    [SerializeField] private GameObject strawPrefab;
    [SerializeField] private GameObject stonePrefab;
    [SerializeField] private GameObject bonePrefab;

    private GameObject viewedObject; // --- object currently being pointed to by the camera ---
    private MeshRenderer viewedObjectMesh;
    private GameObject grabbedObject; // --- object currently being held by the player ---
    private Transform grabbedObjectTrans;
    private Rigidbody grabbedObjectRB;

     private float pickUpDistance; //distance at which you can pickup an item
    private float lerpSpeed; //speed for item lerping to your camera
    //private float throwSpeed; //velocity for which you throw a held object
    private bool eaten = false;

    PopupManager popupManager;

    List<String> viewedObjects;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pickUpDistance = 5f;
        lerpSpeed = 5f;
        //throwSpeed = 5f;
        popupManager = FindAnyObjectByType<PopupManager>();
    }

    // Update is called once per frame
    void Update()
    {
        //TODO: looking from one object to another keeps prior object highlighted, holding item 
        if ( viewedObject == null && Physics.Raycast(playerCameraTrans.position, playerCameraTrans.forward, out RaycastHit raycastHit, pickUpDistance, interactableLayerMask))
        {
            viewedObject = raycastHit.collider.gameObject;
            HighlightObject();
        } 
        else if (viewedObject != null && !Physics.Raycast(playerCameraTrans.position, playerCameraTrans.forward, out raycastHit, pickUpDistance, interactableLayerMask))
        {
            noViewedObject();
        }

        if (Mouse.current.leftButton.wasPressedThisFrame && grabbedObject == null){
            Grab();
        }
        if (Mouse.current.rightButton.wasPressedThisFrame && grabbedObject != null)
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
            if (grabbedObject.name == "Metal_Bucket")
            {
                BucketScript bukScr = grabbedObject.GetComponent<BucketScript>();
                if (bukScr.isCooked())
                {
                    popupManager.ShowPopup("Just what the doctor ordered.", 3);
                    BGMusic.instance.PlaySFX(BGMusic.instance.drinking);
                    eaten = true;
                } else
                {
                    popupManager.ShowPopup("Might be able to cook bone broth with this...", 3);
                }
            }
        }
        else
        {
            if (viewedObject == null) { return; }
            if (viewedObject.name == "HayRoll")
            {
                grabbedObject = Instantiate(strawPrefab, viewedObject.GetComponent<Transform>().position, Quaternion.identity);
                grabbedObjectTrans = grabbedObject.GetComponent<Transform>();
                grabbedObjectRB = grabbedObject.GetComponent<Rigidbody>();
                grabbedObjectRB.useGravity = false;
                grabbedObjectRB.isKinematic = true;
            }
            if (viewedObject.name == "StonePile")
            {
                grabbedObject = Instantiate(stonePrefab, viewedObject.GetComponent<Transform>().position, Quaternion.identity);
                grabbedObjectTrans = grabbedObject.GetComponent<Transform>();
                grabbedObjectRB = grabbedObject.GetComponent<Rigidbody>();
                grabbedObjectRB.useGravity = false;
                grabbedObjectRB.isKinematic = true;
            }
            if (viewedObject.name == "BonePile(Clone)")
            {
                viewedObject.GetComponent<Rigidbody>().isKinematic = true; //make bone pile not move after spawning (spawned bones dont move it)
                grabbedObject = Instantiate(bonePrefab, viewedObject.GetComponent<Transform>().position, Quaternion.identity);
                grabbedObjectTrans = grabbedObject.GetComponent<Transform>();
                grabbedObjectRB = grabbedObject.GetComponent<Rigidbody>();
                grabbedObjectRB.useGravity = false;
                grabbedObjectRB.isKinematic = true;
            }
            if (viewedObject.name == "Jail_Door")
            {
                popupManager.ShowPopup("It's locked.", 3);
            }
            if (viewedObject.name == "Rat")
            {
                popupManager.ShowPopup("It's too fast for me to grab. Maybe I can toss something at it...", 3);
            }
            if (viewedObject.name == "Grate")
            {
                popupManager.ShowPopup("I'd need a hooked rope if I have any hope of getting up that way...", 3);
            }
            if (viewedObject.name == "PlankPile")
            {
                popupManager.ShowPopup("Maybe theres something to light this with...", 3);
            }
            if (viewedObject.name == "EscapeBox")
            {
                if (!eaten)
                {
                    popupManager.ShowPopup("I'm too weak to climb. Maybe I can boil some stew...", 3);
                } else
                {
                    BGMusic.instance.PlaySFX(BGMusic.instance.win);
                    popupManager.ShowPopup("I knew they wouldn't keep me long.", 3);
                    //WIN CONDITION
                    StartCoroutine(ChangeSceneDelay());
                }
            }
        }
    }

    private IEnumerator ChangeSceneDelay()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene("Menu");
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
