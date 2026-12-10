using UnityEngine;
using System;

public class PlayYourFuckingAnimationWhenCodeEnteredScript : MonoBehaviour
{

    private Animator DaAnimator;
    private Collider DaCollider;
    private void Awake()
    {
        DaAnimator = GetComponent<Animator>();
        DaCollider = GetComponent<Collider>();
    }
    private void OnEnable()
    {
        KeyPadScript.CorrectCodeEntered += PlayAnimationYouHave;
    }
    private void OnDisable()
    {
        KeyPadScript.CorrectCodeEntered -= PlayAnimationYouHave;
    }

private void PlayAnimationYouHave(){
    DaAnimator.Play("DoorOpenAnimation");//Note that "DoorOpenAnimation" is just what Kyle called it this time, not in general, so it won't work on other animations as is...
    DaCollider.enabled = false;
}
}