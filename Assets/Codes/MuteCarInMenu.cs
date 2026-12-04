using UnityEngine;
using UnityEngine.SceneManagement;

public class MuteCarInMenu : MonoBehaviour
{
    private AudioSource[] carAudioSources;

    void Start()
    {
        carAudioSources = GetComponentsInChildren<AudioSource>();
    }

    void Update()
    {
        // Checks if MenuScene is currently loaded in the Hierarchy
        bool menuIsOpen = SceneManager.GetSceneByName("MenuScene").isLoaded;

        foreach (AudioSource source in carAudioSources)
        {
            source.mute = menuIsOpen;
        }
    }
}
