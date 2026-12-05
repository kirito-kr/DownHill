using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro; // Required for TextMeshPro Dropdowns

public class SettingsMenu : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] public GameObject settingsPopupPanel;
    [SerializeField] public TMP_Dropdown qualityDropdown;
    [SerializeField] public Slider volumeSlider;

    void Start()
    {
        // 1. Hide popup when game starts
        settingsPopupPanel.SetActive(false);

        // 2. Auto-fill the Dropdown with your Quality names (Low, Medium, High)
        qualityDropdown.ClearOptions();
        List<string> options = new List<string>(QualitySettings.names);
        qualityDropdown.AddOptions(options);
        qualityDropdown.value = QualitySettings.GetQualityLevel();
        qualityDropdown.RefreshShownValue();

        // 3. Set slider to current volume
        volumeSlider.value = AudioListener.volume;
    }

    // --- Button Functions ---
    public void OpenSettings()
    {
        settingsPopupPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPopupPanel.SetActive(false);
    }

    public void ToggleSettings()
    {
        // Flips true to false, or false to true
        settingsPopupPanel.SetActive(!settingsPopupPanel.activeSelf);
    }


    // --- Dropdown Function ---
    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
    }

    // --- Slider Function ---
    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
    }

    // select car / go garage
    public void OpenGarage()
    {
        SceneManager.LoadScene("GarageScene", LoadSceneMode.Single);
    }
}
