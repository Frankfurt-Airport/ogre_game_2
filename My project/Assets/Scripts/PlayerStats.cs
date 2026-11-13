using UnityEngine;

namespace OgreGame
{
    public class PlayerStats : MonoBehaviour
    {
        public int healthLevel = 10;
        public int maxHealth;
        public int currentHealth;
        public HealthBar healthBar;
        private AnimatorHandler animatorHandler;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            maxHealth = SetMaxHealthFromHealthLevel();
            currentHealth = maxHealth;
            healthBar.SetMaxHealth(maxHealth);
            animatorHandler = GetComponent<AnimatorHandler>();
        }

        private int SetMaxHealthFromHealthLevel()
        {
            maxHealth = healthLevel * 10;
            return maxHealth;
        }

        public void TakeDamage(int damage)
        {
            currentHealth = currentHealth - damage;
            healthBar.SetCurrentHealth(currentHealth);

            if(currentHealth <= 0)
            {
                animatorHandler.PlayTargetAnimation("Death", true);
                animatorHandler.StopRotation();
            }
        }

    }
}

