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
        private AnimatorHandler animatorHandler;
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

        void Update()
        {
            
        }

        private int SetMaxHealthFromHealthLevel()
        {
            maxHealth = healthLevel * 10;
            return maxHealth;
        }

        private float SetMaxStaminaFromStaminaLevel()
        {
            maxStamina = staminaLevel * 3;
            return maxStamina;
        }

        public void TakeDamage(int damage)
        {

            if (playerManager.isInvulnerable)
            {
                return;
            }
            currentHealth = currentHealth - damage;
            healthBar.SetCurrentHealth(currentHealth);

            if(currentHealth <= 0)
            {
                animatorHandler.PlayTargetAnimation("Death", true);
                animatorHandler.StopRotation();
                StartCoroutine(AfterDeath());
            }
        }

        IEnumerator AfterDeath()
        {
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

