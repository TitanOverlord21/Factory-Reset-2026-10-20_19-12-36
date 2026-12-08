using UnityEngine;
using System;

public class PlayYourFuckingAnimationWhenCodeEnteredScript : MonoBehaviour
{

    private Animator DaAnimator;
    private void Awake()
    {
        DaAnimator = GetComponent<Animator>();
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
    DaAnimator.Play("DoorOpenAnimation");
}
}