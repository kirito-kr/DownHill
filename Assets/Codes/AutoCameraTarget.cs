using UnityEngine;
using Unity.Cinemachine; // Required for Cinemachine 3 (Unity 6)

public class AutoCameraTarget : MonoBehaviour
{
    [SerializeField] private string targetName = "CameraLookPosition";
    private CinemachineCamera cineCamera;

    private void Awake()
    {
        cineCamera = GetComponent<CinemachineCamera>();
    }

    private void Start()
    {
        AssignTarget();
    }

    public void AssignTarget()
    {
        GameObject lookTarget = GameObject.Find(targetName);

        if (lookTarget != null && cineCamera != null)
        {
            // Setting Follow automatically populates Tracking Target in Cinemachine 3
            cineCamera.Follow = lookTarget.transform;
        }
        else
        {
            Debug.LogWarning($"Could not find {targetName} in the scene!");
        }
    }
}
