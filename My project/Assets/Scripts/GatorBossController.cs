using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;
using Ilumisoft.HealthSystem;
using System.Collections;

namespace OgreGame
{
    public class GatorBossController : MonoBehaviour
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

        CapsuleCollider clider;

        bool playerInRange;

        bool coroutineRunning;

        bool startMovingBoss;

        [SerializeField]
        PlayerStats playerStats;

        Vector3 defaultPosition;

        [SerializeField]
        Transform bigBossGator;

        bool otherCoroutineRunning;

       

        


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            targetTransform = PlayerTracker.instance.player.transform;
            animator = GetComponentInParent<Animator>();
            navMeshAgent = GetComponentInParent<NavMeshAgent>();
            animator.applyRootMotion = false;
            clider = GetComponent<CapsuleCollider>();
            playerInRange = false;
            coroutineRunning = false;
            startMovingBoss = false;
            defaultPosition = transform.position;
            otherCoroutineRunning = false;
        }


        void OnTriggerStay(Collider other)
        {
            if(other.tag == "Player")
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
            if(fogGate.activated && !animator.GetBool("IsDead") && startMovingBoss)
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
                    animator.Play("Attack1");
                }
                else
                {
                    navMeshAgent.SetDestination(targetTransform.position);
                    animator.Play("Walk");
                }
            }
            if(playerStats.currentHealth <= 0 && !otherCoroutineRunning)
            {
                StartCoroutine(BossInactive());
            }

            healthBar.SetCurrentHealth(health.CurrentHealth);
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
            bigBossGator.position = new Vector3(defaultPosition.x, 1, defaultPosition.z);
            navMeshAgent.SetDestination(bigBossGator.position);
            coroutineRunning = false;
            animator.Play("Idle");
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, maxAttackDistance);
        }
    }
}
