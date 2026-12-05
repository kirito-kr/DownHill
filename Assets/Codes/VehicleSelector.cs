using UnityEngine;
using UnityEngine.SceneManagement;

public class VehicleSelector : MonoBehaviour
{
    [Header("Assign your showcase cars in order")]
    public GameObject[] vehicles;
    private int currentIndex = 0;

    void Start()
    {
        // Load previously chosen car (defaults to 0)
        currentIndex = PlayerPrefs.GetInt("SelectedVehicle", 0);
        ShowVehicle(currentIndex);
    }

    public void NextVehicle()
    {
        currentIndex = (currentIndex + 1) % vehicles.Length;
        ShowVehicle(currentIndex);
    }

    public void PreviousVehicle()
    {
        currentIndex--;
        if (currentIndex < 0) currentIndex = vehicles.Length - 1;
        ShowVehicle(currentIndex);
    }

    private void ShowVehicle(int index)
    {
        for (int i = 0; i < vehicles.Length; i++)
        {
            vehicles[i].SetActive(i == index);
        }

        // Save selection immediately
        PlayerPrefs.SetInt("SelectedVehicle", index);
        PlayerPrefs.Save();
    }

    public void StartGame()
    {
        SceneManager.LoadScene("GameScene", LoadSceneMode.Single);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MenuScene", LoadSceneMode.Single);
    }
}
