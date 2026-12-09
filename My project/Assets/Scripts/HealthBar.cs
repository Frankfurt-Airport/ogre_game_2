// Written by Henry Schmidt

using UnityEngine;
using UnityEngine.UI;


namespace OgreGame
{
    public class HealthBar : MonoBehaviour
    {
        public Slider slider;

        /*
         * updates health bar slider values
         */

        public void SetMaxHealth(int maxHealth)
        {
            slider.maxValue = maxHealth;
            slider.value = maxHealth;
        }

        public void SetCurrentHealth(float currentHealth)
        {
            slider.value = currentHealth;
        }
    }
}
