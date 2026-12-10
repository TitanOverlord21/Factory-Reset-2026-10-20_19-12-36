using TMPro;
using UnityEngine;

public class VictoryManager : MonoBehaviour
{


    public TextMeshProUGUI LoopsText;
    public TextMeshProUGUI TimeText;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int attemptscounter = Timer.loopCount;
        LoopsText.text = attemptscounter.ToString();
        TimeText.text = Time.time.ToString("F0");

    }

    // Update is called once per frame
    void Update()
    {
        
    }



    public void EndTheGame()
    {
        if( UnityEditor.EditorApplication.isPlaying )
        {
            UnityEditor.EditorApplication.isPlaying = false;
        }
        else {
            Application.Quit();
        }


    }
}
