using UnityEngine;
using Ilumisoft.HealthSystem;
using System.Collections;

namespace OgreGame
{
    public class TestDamageEnemy : MonoBehaviour
    {
        [SerializeField]
        public float damage = 30;
        private BoxCollider clider;
        InputHandler inputHandler;
        private bool isAttacking;
        private bool canAttack;
        private AnimatorHandler animatorHandler;

        void Start()
        {
            clider = GetComponent<BoxCollider>();
            inputHandler = GetComponentInParent<InputHandler>();
            animatorHandler = GetComponentInParent<AnimatorHandler>();
            canAttack = true;

        }

        void Update()
        {
            if (inputHandler.clickTestFlag && canAttack)
            {
                isAttacking = true;
                canAttack = false;

                StartCoroutine(ExecuteAfterTime1(0.1f));
                
                StartCoroutine(ExecuteAfterTime2(1.6f));
                
            }
        }
        private void OnTriggerEnter(Collider other)
        {
            if (isAttacking)
            {
                Health health = other.GetComponent<Health>();
                if (health != null)
                {
                    
                    health.ApplyDamage(damage);
                    isAttacking = false;
                    clider.enabled = false;
                    clider.enabled = true;
                }
            }
        }

        IEnumerator ExecuteAfterTime1(float time)
        {
            yield return new WaitForSeconds(time);
            clider.enabled = false;
            clider.enabled = true;

        }
        IEnumerator ExecuteAfterTime2(float time)
        {
            yield return new WaitForSeconds(time);
            isAttacking = false;
            canAttack = true;

        }
    }
}
