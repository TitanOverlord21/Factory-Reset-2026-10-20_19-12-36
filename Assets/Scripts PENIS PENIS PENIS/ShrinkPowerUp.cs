using UnityEditor;
using UnityEngine;

public class ShrinkPowerUp : MonoBehaviour
{
    [SerializeField] private Character Character;

    private void Awake()
    {
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Character.ShrinkPlayer();
            Destroy(gameObject);
        }

    }

}
