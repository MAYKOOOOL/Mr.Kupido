
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class AudioManager : MonoBehaviour
{
    [Header("------Audio Source-----")]
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    [Header("------Audio Clip-----")]
    public AudioClip lobby;
    public AudioClip level1;
    public AudioClip lobby1;

    private void Start()
    {
        musicSource.clip = lobby;
        musicSource.loop = true;
        musicSource.Play();

        SceneManager.sceneLoaded += OnSceneLoaded;

    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {

        if (scene.name != "Main Menu") 
        {
            musicSource.loop = false; 
            musicSource.clip = level1;
            musicSource.Play();
        }

        if (scene.name == "Map Selection")
        {
            musicSource.loop = true;
            musicSource.clip = lobby1;
            musicSource.Play();
        }

        if (scene.name == "City")
        {
            musicSource.loop = true;
            musicSource.clip = level1;
            musicSource.Play();
        }


    }

    private void OnDestroy()
    {

        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
