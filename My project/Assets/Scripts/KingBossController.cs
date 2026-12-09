// Written by Henry Schmidt and Melanie Veith

using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;
using Ilumisoft.HealthSystem;
using System.Collections;

namespace OgreGame
{
    public class KingBossController : MonoBehaviour
    {
        [SerializeField]
        FogGate fogGate;
        Transform targetTransform;
        [SerializeField]
        float maxAttackDistance = 0;
        private Animator animator;
        NavMeshAgent navMeshAgent;

        [SerializeField]
        Health health;

        [SerializeField]
        public HealthBar healthBar;

        [SerializeField]
        CapsuleCollider attackCollider;

        bool playerInRange;

        bool coroutineRunning;

        bool startMovingBoss;

        [SerializeField]
        PlayerStats playerStats;

        Vector3 defaultPosition;

        [SerializeField]
        Transform kingTransform;

        bool otherCoroutineRunning;

        bool bossAttacking;






        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            targetTransform = PlayerTracker.instance.player.transform;
            animator = GetComponentInParent<Animator>();
            navMeshAgent = GetComponentInParent<NavMeshAgent>();
            animator.applyRootMotion = false;
            playerInRange = false;
            coroutineRunning = false;
            startMovingBoss = false;
            defaultPosition = transform.position;
            otherCoroutineRunning = false;
            bossAttacking = false;
        }

        // same thing as gator boss
        // if boss collider is touching player collider, then player "in range"
        void OnTriggerStay(Collider other)
        {
            if (other.tag == "Player")
            {
                playerInRange = true;
            }
        }
        void OnTriggerExit(Collider other)
        {
            if (other.tag == "Player")
            {
                playerInRange = false;
            }
        }


        // Update is called once per frame
        // checks for conditions and runs coroutines
        void Update()
        {
            if (fogGate.activated && !animator.GetBool("IsDead") && !coroutineRunning)
            {
                StartCoroutine(BossActive());
            }
            if (fogGate.activated && !animator.GetBool("IsDead") && startMovingBoss)
            {
                float distanceToPlayer = Vector3.Distance(targetTransform.position, transform.position);
                if (playerInRange)
                {
                    StartCoroutine(BossAttacking());
                }
                else
                {
                    if (!bossAttacking)
                    {
                        navMeshAgent.SetDestination(targetTransform.position);
                        animator.Play("WalkingF2");
                    }
                }
            }
            if (playerStats.currentHealth <= 0 && !otherCoroutineRunning)
            {
                StartCoroutine(BossInactive());
            }

            healthBar.SetCurrentHealth(health.CurrentHealth);
        }
        // coroutines

        IEnumerator BossAttacking()
        {
            bossAttacking = true;
            animator.Play("Attack1");
            yield return new WaitForSeconds(2.867f);
            bossAttacking = false;
        }

        IEnumerator BossActive()
        {
            coroutineRunning = true;
            yield return new WaitForSeconds(5.0f);
            startMovingBoss = true;
            otherCoroutineRunning = false;

        }

        IEnumerator BossInactive()
        {
            yield return new WaitForSeconds(10.0f);
            otherCoroutineRunning = true;
            startMovingBoss = false;
            kingTransform.position = new Vector3(defaultPosition.x, 0, defaultPosition.z);
            navMeshAgent.SetDestination(kingTransform.position);
            coroutineRunning = false;
            animator.Play("Idle2");
        }
        // visualize field of view of boss in the scene editor

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, maxAttackDistance);
        }
    }
}
