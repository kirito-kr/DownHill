using UnityEngine;

public class VehicleSpawner : MonoBehaviour
{
    [Header("Drag your playable car prefabs in the EXACT same order as GarageScene")]
    public GameObject[] playableCarPrefabs;

    [Header("Where the car should spawn")]
    public Transform spawnPoint;

    void Awake()
    {
        // 1. Read the car index saved by GarageScene (defaults to 0)
        int selectedIndex = PlayerPrefs.GetInt("SelectedVehicle", 0);

        // 2. Safety fallback if the index is out of bounds
        if (selectedIndex < 0 || selectedIndex >= playableCarPrefabs.Length)
        {
            selectedIndex = 0;
        }

        // 3. Use this object's transform if spawnPoint wasn't manually assigned
        Transform targetLocation = (spawnPoint != null) ? spawnPoint : transform;

        // 4. Spawn the chosen car at the exact position and rotation
        GameObject spawnedCar = Instantiate(
            playableCarPrefabs[selectedIndex],
            targetLocation.position,
            targetLocation.rotation
        );
    }
}
