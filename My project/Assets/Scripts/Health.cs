// this script came with the health bar asset from the Unity Asset Store
// but was edited by Melanie Veith and Henry Schmidt
// and efforts were taken to understand how the code works
using System.Collections;
using System.Diagnostics;
using System.Reflection;
using UnityEngine;

namespace Ilumisoft.HealthSystem
{
    /// <summary>
    /// Default implementation of the health component.
    /// It allows you to define a max health and an initial health ratio in the inspector.
    /// </summary>
    [AddComponentMenu("Health System/Health")]
    public class Health : HealthComponent
    {
        [Tooltip("The max amount of health that can be assigned")]
        [SerializeField]
        private float maxHealth = 100.0f;

        [Tooltip("The initial amount of health assigned")]
        [SerializeField, Range(0, 1)]
        private float initialRatio = 1.0f;

        /// <summary>
        /// Gets or sets the max amount of health
        /// </summary>
        public override float MaxHealth { get => maxHealth; set => maxHealth = value; }

        /// <summary>
        /// Gets the current amount of health
        /// </summary>
        public override float CurrentHealth { get; set; } = 0.0f;

        /// <summary>
        /// Returns true if the current amount of health is greater than zero
        /// </summary>
        public override bool IsAlive => CurrentHealth > 0.0f;

        [SerializeField]
        private Animator animator;

        private void Awake()
        {
            SetHealth(maxHealth * initialRatio);
            // animator = GetComponent<Animator>();
        }

        /// <summary>
        /// Sets the given amount of health
        /// </summary>
        /// <param name="health"></param>
        public override void SetHealth(float health)
        {
            float previousHealth = CurrentHealth;

            CurrentHealth = Mathf.Clamp(health, 0, MaxHealth);

            float difference = health - previousHealth;

            if (difference > 0.0f)
            {
                OnHealthChanged?.Invoke(difference);
            }
        }

        /// <summary>
        /// Adds the given amount of health
        /// </summary>
        /// <param name="amount"></param>
        public override void AddHealth(float amount)
        {
            if (IsAlive == false)
            {
                return;
            }

            float previousHealth = CurrentHealth;

            CurrentHealth += amount;

            CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);

            float changeAmount = CurrentHealth - previousHealth;

            if (changeAmount > 0.0f)
            {
                OnHealthChanged?.Invoke(changeAmount);
            }
        }

        /// <summary>
        /// Applies the given amount of damage
        /// </summary>
        /// <param name="damage"></param>
        public override void ApplyDamage(float damage)
        {
            if (IsAlive == false)
            {
                return;
            }

            float previousHealth = CurrentHealth;

            CurrentHealth = Mathf.Clamp(CurrentHealth - damage, 0, MaxHealth);

            float changeAmount = CurrentHealth - previousHealth;

            if (Mathf.Abs(changeAmount) > 0.0f)
            {
                OnHealthChanged?.Invoke(changeAmount);
            // part edited by Melanie Veith and Henry Schmidt
            // there was nothing in the "if" statement originally
            // so code was added for when the enemy dies (this health code is used for enemies only)
                if (CurrentHealth <= 0.0f)
                {
                    OnHealthEmpty?.Invoke();
                    animator.applyRootMotion = true;
                    animator.SetBool("IsDead", true);

                    float deathDuration;
                    // the bodies of basic enemies will disappear after 2.5 seconds
                    if (maxHealth < 600)
                    {
                        deathDuration = 2.5f;
                    }
                    // the bodies of bosses will disappear after 7.5 seconds
                    else
                    {
                        deathDuration = 7.5f;
                    }
                    StartCoroutine(ExecuteAfterTime(deathDuration));
                        
                
                }
            }
        }
        // also added Coroutine
        // after 2.5 seconds or 7.5 seconds, the enemy's body will disappear
        IEnumerator ExecuteAfterTime(float time)
        {
            yield return new WaitForSeconds(time);
            Destroy(gameObject);
        }
        
    }
}