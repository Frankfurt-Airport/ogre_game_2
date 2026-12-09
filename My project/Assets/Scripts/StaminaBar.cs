// Written by Henry Schmidt

using UnityEngine;
using UnityEngine.UI;

namespace OgreGame
{
    public class StaminaBar : MonoBehaviour
    {
        public Slider slider;


        /*
         * updates health bar slider values
         */


        public void SetMaxStamina(float maxStamina)
        {
            slider.maxValue = maxStamina;
            slider.value = maxStamina;
        }

        public void SetCurrentStamina(float currentStamina)
        {
            slider.value = currentStamina;
        }
    }
}
