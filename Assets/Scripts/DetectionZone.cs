using UnityEngine;

public class DetectionZone : MonoBehaviour
{
    [SerializeField] private SecurityCamera _securityCamera;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _securityCamera.DetectPlayer();
        }
    }
}