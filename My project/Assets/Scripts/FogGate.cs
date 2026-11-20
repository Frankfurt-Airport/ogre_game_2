using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace OgreGame
{
    public class FogGate : MonoBehaviour
    {

        Transform playerTransform;
        [SerializeField]
        CanvasGroup canvasGroup1;
        [SerializeField]
        float maxDistanceAway;
        public bool activated;

        [SerializeField]
        CanvasGroup canvasGroup2;

        [SerializeField]
        ParticleSystem part;

        BoxCollider clider;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            playerTransform = PlayerTracker.instance.player.transform;
            activated = false;
            part = GetComponentInChildren<ParticleSystem>();
            clider = GetComponent<BoxCollider>();
        }

        // Update is called once per frame
        void Update()
        {
            float distance = Vector3.Distance(playerTransform.position, transform.position);
            if (distance <= maxDistanceAway && !activated)
            {
                canvasGroup1.alpha = 1;
                bool pressedE = Input.GetKey(KeyCode.E);
                if (pressedE)
                {
                    activated = true;
                    part.Stop();
                    clider.enabled = false;
                }
            }
            else
            {
                canvasGroup1.alpha = 0;
            }
            if (activated)
            {
                canvasGroup2.alpha = 1;
            }
        }
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, maxDistanceAway);
        }
    }
}
