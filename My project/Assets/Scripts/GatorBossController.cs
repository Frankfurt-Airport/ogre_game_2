using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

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
       



        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            targetTransform = PlayerTracker.instance.player.transform;
            animator = GetComponentInParent<Animator>();
            navMeshAgent = GetComponentInParent<NavMeshAgent>();
            animator.applyRootMotion = false;
        }

        // Update is called once per frame
        void Update()
        {
            if (fogGate.activated && !animator.GetBool("IsDead"))
            {
                float distanceToPlayer = Vector3.Distance(targetTransform.position, transform.position);
                if(distanceToPlayer <= maxAttackDistance)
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
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, maxAttackDistance);
        }
    }
}
