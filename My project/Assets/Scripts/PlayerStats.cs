// Written by Henry Schmidt
// Code sourced from https://youtu.be/iJSfBwC121c

using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace OgreGame
{
    public class PlayerStats : MonoBehaviour
    {
        public int healthLevel = 10;
        public int maxHealth;
        public int currentHealth;

        public int staminaLevel = 10;
        public float maxStamina;
        public float currentStamina;
        private float oldStamina;

        public HealthBar healthBar;
        public StaminaBar staminaBar;
        public AnimatorHandler animatorHandler;
        PlayerManager playerManager;
        private bool coroutineRunning = false;

        [SerializeField]
        private Checkpoint checkpoint;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            playerManager = GetComponent<PlayerManager>();
            animatorHandler = GetComponent<AnimatorHandler>();

            maxHealth = SetMaxHealthFromHealthLevel();
            currentHealth = maxHealth;
            healthBar.SetMaxHealth(maxHealth);

            maxStamina = SetMaxStaminaFromStaminaLevel();
            currentStamina = maxStamina;
            staminaBar.SetMaxStamina(maxStamina);



        }

        private int SetMaxHealthFromHealthLevel()
        {
            // sets player health to 10 times their "health level"
            maxHealth = healthLevel * 10;
            return maxHealth;
        }

        private float SetMaxStaminaFromStaminaLevel()
        {
            // sets player stamina to 3 times their "stamina level"
            maxStamina = staminaLevel * 3;
            return maxStamina;
        }

        public void TakeDamage(int damage)
        {
            // does damage to player unless they're dodge rolling
            if (playerManager.isInvulnerable)
            {
                return;
            }
            currentHealth = currentHealth - damage;
            healthBar.SetCurrentHealth(currentHealth);

            // plays death animation and coroutine if player dies
            if(currentHealth <= 0)
            {
                animatorHandler.PlayTargetAnimation("Death", true);
                animatorHandler.StopRotation();
                StartCoroutine(AfterDeath());
            }
        }

        IEnumerator AfterDeath()
        {
            // waits 10 seconds, returns player to last checkpoint, restores health and potions
            yield return new WaitForSeconds(10.0f);
            checkpoint.ReturnToCheckpoint();
            currentHealth = maxHealth;
            healthBar.SetCurrentHealth(currentHealth);
            animatorHandler.PlayTargetAnimation("Movement", false);
            animatorHandler.CanRotate();
            StopCoroutine(AfterDeath());
        }

        public void Heal(int amount)
        {
            
            StartCoroutine(HealAfterTime(amount, 1.0f));
        }

        IEnumerator HealAfterTime(int amount, float time)
        {
            // restores health after a short duration after drinking
            yield return new WaitForSeconds(time);
            if (currentHealth + amount <= maxHealth)
            {
                currentHealth = currentHealth + amount;
                healthBar.SetCurrentHealth(currentHealth);
                yield break;
            }
            if (currentHealth + amount > maxHealth)
            {
                currentHealth = maxHealth;
                healthBar.SetCurrentHealth(currentHealth);
                yield break;
            }
        }

        public void TakeStaminaDamage(float damage)
        {
            // reduces stamina once player does certain actions
            if (currentStamina - damage > 0)
            {
                currentStamina = currentStamina - damage;
                staminaBar.SetCurrentStamina(currentStamina);
            }
            else
            {
                currentStamina = 0;
                staminaBar.SetCurrentStamina(0);
            }
            RegenerateStamina();
        }
        
        public void RegenerateStamina()
        {
            // checks if the player is already regenerating stamina
            // resets cooldown if they are
            if (!coroutineRunning)
            {
                StartCoroutine(RegenStamina());
            }
            else
            {
                StopAllCoroutines();
                StartCoroutine(RegenStamina());
            }
        }

        IEnumerator RegenStamina()
        {
            // slowly increases stamina after a delay
            // delay time depends on whether the player just hit 0 stamina or not
            coroutineRunning = true;
            if (currentStamina > 0 && currentStamina < maxStamina)
            {
                yield return new WaitForSeconds(1.5f);
                while (currentStamina < maxStamina)
                {
                    currentStamina += maxStamina / 50;
                    staminaBar.SetCurrentStamina(currentStamina);
                    yield return new WaitForSeconds(0.05f);
                }
                if (currentStamina > maxStamina)
                {
                    currentStamina = maxStamina;
                    staminaBar.SetCurrentStamina(currentStamina);
                }
            }
            else if (currentStamina <= 0)
            {
                yield return new WaitForSeconds(2.5f);
                while (currentStamina < maxStamina)
                {
                    currentStamina += maxStamina / 50;
                    staminaBar.SetCurrentStamina(currentStamina);
                    yield return new WaitForSeconds(0.05f);
                }
                if (currentStamina > maxStamina)
                {
                    currentStamina = maxStamina;
                    staminaBar.SetCurrentStamina(currentStamina);
                }
            }
            else
            {
                yield break;
            }
            coroutineRunning = false;
        }
    }
}

