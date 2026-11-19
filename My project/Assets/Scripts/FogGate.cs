using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace OgreGame
{
    public class FogGate : MonoBehaviour
    {

        Transform playerTransform;
        [SerializeField]
        CanvasGroup canvasGroup;
        [SerializeField]
        float maxDistanceAway;
        public bool activated;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            playerTransform = PlayerTracker.instance.player.transform;
            activated = false;
        }

        // Update is called once per frame
        void Update()
        {
            float distance = Vector3.Distance(playerTransform.position, transform.position);
            if (distance <= maxDistanceAway && !activated)
            {
                canvasGroup.alpha = 1;
                bool pressedE = Input.GetKey(KeyCode.E);
                if (pressedE)
                {
                    activated = true;
                }
            }
            else
            {
                canvasGroup.alpha = 0;
            }
        }
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, maxDistanceAway);
        }
    }
}
