using UnityEngine;
using System;
using System.Collections.Generic;
using System.Threading;

public class KeyPadScript : MonoBehaviour
{

    [SerializeField] private List <int> CorrectCode = new List<int>();
    private List <int> CodeEntered = new List<int>();

    public static event Action CorrectCodeEntered;
    public AudioClip neutralSound;
    public AudioClip negativeSound;


    private void OnEnable()
    {
        // StairsForNow.StairFixed1 += FixSelf1;
        Eyes.Interacted += ButtonIsClicked;
    }
    private void OnDisable()
    {
        // StairsForNow.StairFixed1 -= FixSelf1;
        Eyes.Interacted -= ButtonIsClicked;
    }

    //Just so it's easy to read, I'm going to bruteforce this in a way that doesn't scale at all to more keys
    private void ButtonIsClicked(string TargetStruck){
        if (TargetStruck == "Button01"){
            CodeEntered.Add(1);
            GetComponent<AudioSource>().PlayOneShot(neutralSound, 0.7f);
        }
        else if (TargetStruck == "Button02"){
            CodeEntered.Add(2);
            GetComponent<AudioSource>().PlayOneShot(neutralSound, 0.7f);
        }
        else if (TargetStruck == "Button03"){
            CodeEntered.Add(3);
            GetComponent<AudioSource>().PlayOneShot(neutralSound, 0.7f);
        }
        else if (TargetStruck == "Button04"){
            CodeEntered.Add(4);
            GetComponent<AudioSource>().PlayOneShot(neutralSound, 0.7f);
        }
        else if (TargetStruck == "Button05"){
            CodeEntered.Add(5);
            GetComponent<AudioSource>().PlayOneShot(neutralSound, 0.7f);
        }
        else if (TargetStruck == "Button06"){
            CodeEntered.Add(6);
            GetComponent<AudioSource>().PlayOneShot(neutralSound, 0.7f);
        }
        else if (TargetStruck == "Button07"){
            CodeEntered.Add(7);
            GetComponent<AudioSource>().PlayOneShot(neutralSound, 0.7f);
        }
        else if (TargetStruck == "Button08"){
            CodeEntered.Add(8);
            GetComponent<AudioSource>().PlayOneShot(neutralSound, 0.7f);
        }
        else if (TargetStruck == "Button09"){
            CodeEntered.Add(9);
            GetComponent<AudioSource>().PlayOneShot(neutralSound, 0.7f);
        }
        else if (TargetStruck == "Button10"){
            CodeEntered.Clear();
            GetComponent<AudioSource>().PlayOneShot(neutralSound, 0.7f);
        }
        else if (TargetStruck == "Button11"){
            CodeEntered.Add(0);
            GetComponent<AudioSource>().PlayOneShot(neutralSound, 0.7f);
        }
        else if (TargetStruck == "Button12"){
            CheckCode();
            CodeEntered.Clear();
        }
    }

    private void CheckCode (){
    // Debug.Log(CorrectCode);
    // Debug.Log(CodeEntered); Won't work btw. It just says it's a list of ints or something lmao


    //Most disgusting brute force method known to man holy shit
    
    if (CodeEntered[0] == CorrectCode[0]){
        if (CodeEntered[1] == CorrectCode[1]){
            if (CodeEntered[2] == CorrectCode[2]){
                if (CodeEntered[3] == CorrectCode[3]){    
        Destroy(gameObject);
        CorrectCodeEntered?.Invoke();
    }   
    }
    }
    }
    GetComponent<AudioSource>().PlayOneShot(negativeSound, 0.7f);
        // if (CorrectCode = CodeEntered){
        //     Debug.Log("This is where it does something for the right code");
        // }
    }
}
