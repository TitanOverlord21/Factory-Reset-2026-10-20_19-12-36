using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Eyes : MonoBehaviour
{




    public RawImage reticle;
    public RawImage reticle2;

    // use reticle.enabled = false & reticle2.enabled = true when things are interactable.
    public RaycastHit hit;
    RaycastHit WhatItHit;



    public float sensX;
    public float sensY;

    public Transform orientation;

    [SerializeField] public GameObject hand;
    public float handSkew = 1;


    float xRotation;
    float yRotation;

    public KeyCode Interact = KeyCode.E;

//A camera exists
    private Camera DaCamera;     
//Interact event
    public static event Action <string>Interacted;


    private void Start()
    {

        Ray InteractBeam = DaCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));


        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        //Recognising camera
        //I had to set the tag on PlayerCam to "MainCamera" I also layered player to ignore raycast so it stopped hiting the player every time.
        DaCamera = Camera.main;
    }

    private void Update()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

        yRotation += mouseX;

        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);

        //Checking for interact
        if (Input.GetKeyDown(Interact)){
            ShootInteractBeam();
            hand.transform.localScale = new Vector3(1, 1, 10);
        }



        if (Input.GetKeyUp(Interact))
        {
            hand.transform.localScale = new Vector3(1, 1, 1);
        }



        if(Physics.Raycast(transform.position, transform.forward, out hit, 10f))
        {
            if(hit.collider.CompareTag("interactable"))
            {
                Debug.Log("Interactable");
            }
        }

        }



    }







    //Adam trying to figure out Raycast for interact
    private void ShootInteractBeam(){
        //where to shoot (center of camera)

    //It hits what it hits

    if (Physics.Raycast(InteractBeam, out WhatItHit, 10f)){
        string TargetStruck = WhatItHit.collider.gameObject.name;
        Debug.Log(TargetStruck);
        Interacted?.Invoke(TargetStruck);
    };
    }












}