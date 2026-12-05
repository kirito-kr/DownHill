using UnityEngine;

public class VehicleSpawner : MonoBehaviour
{
    [Header("Must match the exact order in GarageScene")]
    public GameObject[] playableVehicles;
    public Transform spawnPoint;

    void Start()
    {
        int selectedIndex = PlayerPrefs.GetInt("SelectedVehicle", 0);

        // Safety check in case index is out of range
        if (selectedIndex < 0 || selectedIndex >= playableVehicles.Length)
            selectedIndex = 0;

        // Option A: If your playable cars are already placed in GameScene, just enable the chosen one:
        for (int i = 0; i < playableVehicles.Length; i++)
        {
            playableVehicles[i].SetActive(i == selectedIndex);
        }

        // Option B: If you use Prefabs instead, comment out Option A above and uncomment this line:
        // Instantiate(playableVehicles[selectedIndex], spawnPoint.position, spawnPoint.rotation);
    }
}
