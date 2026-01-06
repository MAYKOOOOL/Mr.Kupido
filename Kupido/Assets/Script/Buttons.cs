using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Buttons : MonoBehaviour
{
    public GameObject panelButtons;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Pause()
    {
        panelButtons.SetActive(true);
        Time.timeScale = 0;
    }

    public void Resume()
    {
        panelButtons.SetActive(false);
        Time.timeScale = 1;
    }

    public void Quit()
    {
        SceneManager.LoadScene("Map Selection");
    }
    public void MainMenu()
    {
        SceneManager.LoadScene("Main Menus");
    }

    public void MapSelect()
    {
        SceneManager.LoadScene("Map Selection");
    }

    public void City()
    {
        SceneManager.LoadScene("City");
    }

    public void Show()
    {
        if (panelButtons != null)
        {
            panelButtons.SetActive(true);
        }
    }
    public void Hide()
    {
        if (panelButtons != null)
        {
            panelButtons.SetActive(false);
        }
    }
}
