using UnityEngine;
using System;

public class StairCode1 : MonoBehaviour
{

    [SerializeField] private AudioSource StairPickUpSound;
    // [SerializeField] private AudioSource StairRepairpSound;
    int StairNumber;


    private string NameOfStair;
    // private float RightXValue = 0.0f;
    private float RightXValue = 1.5854739f;
    private float RightYValue = 0.0713622272f;
    private float RightZValue = -0.00720138522f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NameOfStair = gameObject.name;//I guess I could just use gameObject.name instead of NameOfStair every time...
        char StairNumberWord = NameOfStair[11];
        char StairNumberWord2 = NameOfStair[12];
        string StairNumberWord3 = StairNumberWord2.ToString();
        if (StairNumberWord3 == "a")
        {
             StairNumber = int.Parse(StairNumberWord.ToString());

        }
        else
        {
             StairNumber = int.Parse(StairNumberWord2.ToString());
            StairNumber += 10;


        }

        // Debug.Log("strnmbris" + StairNumberWord);
        if (StairNumber != 1){
        StairNumber -= 1;
        // I just had an AI calculate the angle they should follow from my original, simpler code. It just fed me the right number to multiply by now for Rain's stairs instead of mine.
        RightXValue -= (0.02360034f * StairNumber);
        RightYValue += (0.03997959f * StairNumber);
        // Debug.Log(RightYValue + "is the y value");
        RightZValue += (0.0624237f * StairNumber);
        };
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnEnable()
    {
        // StairsForNow.StairFixed1 += FixSelf1;
        Eyes.Interacted += GoInRightPlace;
    }
    private void OnDisable()
    {
        // StairsForNow.StairFixed1 -= FixSelf1;
        Eyes.Interacted -= GoInRightPlace;
    }
    // private void FixSelf1()
    // {
    //     transform.localPosition = new Vector3(0.0f, 3.0f, 8.5f);
    // }

    //when interacted
    private void GoInRightPlace(string TargetStruck)
    {
        //if it's you
        if (TargetStruck == NameOfStair){
            //go in the right place
        transform.localPosition = new Vector3(RightXValue, RightYValue, RightZValue);
        this.transform.eulerAngles = new Vector3(-30f,-20.71f,0);
            // StairPickUpSound.Play(); SHOULD EXIST BUT JUST 4 NOW

            gameObject.layer = LayerMask.NameToLayer("whatIsGround");

        }
    }
}
