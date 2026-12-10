using UnityEngine;
using System;
using UnityEditor.UI;

public class ShrinkPowerUp : MonoBehaviour
{
    public static event Action shrinkTime;

    [SerializeField] private Character Character;



    private void Awake()
    {

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            shrinkTime?.Invoke();
            Character.ShrinkPlayer();
            
        }

    }

}
