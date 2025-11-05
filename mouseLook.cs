using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class mouseLook : MonoBehaviour
{

    public float mouseSensitivity = 200f;
    public float xRotation = 0f;
    public float cosConverted = 0f;
    public float rangeVal = 0f;

    public movement mv;
    public Transform player;
    public PauseMenu pm;
    public Slider sens;
    public Camera playerCam;
    public Slider fov;

    void Awake()
    {
        playerCam = GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!pm.isPaused)
        {
            // Allows the player to look around only when the game is not paused
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

            xRotation -= mouseY;

            //Next two variables used to invert movement and aiming when character is upside down
            //***Need to confine inversion to smaller range and only invert on new movement/aim***
            cosConverted = Mathf.Cos(xRotation * Mathf.PI / 180f);
            rangeVal = (cosConverted / Mathf.Abs(cosConverted));

            //Clamps mouse rotation if player is grounded
            if (!mv.airborne)
            {
                //Normalizes camera rotation to clamp range if player is grounded and camera angle falls within the acceptable boundary
                if (cosConverted >= 0 && Mathf.Abs(xRotation) > 90f)
                {
                    xRotation += Mathf.Ceil((-xRotation - 90) / 360) * 360;
                }

                xRotation = Mathf.Clamp(xRotation, -90f, 90f);
            }

            transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            player.Rotate(Vector3.up * rangeVal * mouseX);
        }
        else
        {
            // Allows the player to edit settings when the game is paused
            mouseSensitivity = sens.value;
            playerCam.fieldOfView = fov.value;
        }
    }
}
