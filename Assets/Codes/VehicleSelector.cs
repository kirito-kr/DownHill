using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class VehicleSelector : MonoBehaviour
{
    [Header("Assign your showcase cars in order")]
    public GameObject[] vehicles;

    [Header("Bottom Carousel UI")]
    public ScrollRect carScrollRect;
    public Button[] carThumbnailButtons;

    private int currentIndex = 0;

    void Start()
    {
        currentIndex = PlayerPrefs.GetInt("SelectedVehicle", 0);

        // Auto-wire every thumbnail button inside the bottom slider
        for (int i = 0; i < carThumbnailButtons.Length; i++)
        {
            int index = i; // Capture index for button click
            carThumbnailButtons[i].onClick.AddListener(() => SelectVehicle(index));
        }

        ShowVehicle(currentIndex);
    }

    public void SelectVehicle(int index)
    {
        if (index < 0 || index >= vehicles.Length) return;
        currentIndex = index;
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

            // Highlight the active thumbnail button slightly larger
            if (i < carThumbnailButtons.Length && carThumbnailButtons[i] != null)
            {
                carThumbnailButtons[i].transform.localScale = (i == index) ? Vector3.one * 1.15f : Vector3.one;
            }
        }

        // Smoothly snap the bottom slider to the selected car
        if (carScrollRect != null && vehicles.Length > 1)
        {
            carScrollRect.horizontalNormalizedPosition = (float)index / (vehicles.Length - 1);
        }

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
