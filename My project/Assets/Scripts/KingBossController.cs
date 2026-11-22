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
                    /* need to figure out how to not play animations while animation is already playing
                    float animationChooser = Random.value * 10;
                    if (animationChooser < 5.0f)
                    {
                        animator.Play("Attack1");
                    }
                    else
                    {
                        animator.Play("Attack2");
                    }
                    */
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

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, maxAttackDistance);
        }
    }
}
