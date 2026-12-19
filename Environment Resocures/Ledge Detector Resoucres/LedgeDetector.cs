using UnityEngine;
using Unity.Cinemachine;

public class LedgeDetector : MonoBehaviour
{ 
    private GameObject playerCamera;
    public CinemachinePositionComposer cameraPositionComposer;
    private BoxCollider2D ledgeCollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerCamera = GameObject.FindGameObjectWithTag("CineCamera");
        cameraPositionComposer = playerCamera.GetComponent<CinemachinePositionComposer>();
        ledgeCollider = GetComponent<BoxCollider2D>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") == true)
        {
            cameraPositionComposer.TargetOffset = new Vector3(2.5f, 0.22f, 0);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") == true)
        {
            cameraPositionComposer.TargetOffset = new Vector3(0f, 0.72f, 0f);
        }
    }
}
