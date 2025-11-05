using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public bool isPaused = false;
    public GameObject pauseMenu;
    public Text sensVal;
    public Slider sens;
    public Text fovVal;
    public Slider fov;

    // Custom cursor vars
    public Texture2D dot;
    private Vector2 offset = new Vector2(-360, 360);

    // Start is called before the first frame update
    void Start()
    {
        pauseMenu.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        //Cursor.SetCursor(dot, offset, CursorMode.Auto);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Pause"))
        {
            // Resumes game if esc is pressed while game is already paused
            if (isPaused)
            {
                ResumeGame();
            }
            // Pauses game if esc is pressed while game is not paused
            else
            {
                PauseGame();
            }
        }

        if (isPaused)
        {
            // Controls text fields in settings menu
            sensVal.text = string.Format("{0:N0}", sens.value);
            fovVal.text = string.Format("{0:N0}", fov.value);
        }
    }

    // Pauses the game and unlocks the mouse
    public void PauseGame()
    {
        pauseMenu.SetActive(true);
        isPaused = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Resumes the game and locks the mouse
    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        isPaused = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Quits the game (duh)
    public void QuitGame()
    {
        Application.Quit();
    }
}
