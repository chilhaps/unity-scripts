using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class stamina : MonoBehaviour
{
    public Slider staminaBar;
    public movement mv;

    // Update is called once per frame
    void Update()
    {
        // Controls the stamina bar in the HUD
        staminaBar.value = mv.stamina;
    }
}
