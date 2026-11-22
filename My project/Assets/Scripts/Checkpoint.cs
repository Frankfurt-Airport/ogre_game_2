using UnityEditor.Experimental.GraphView;
using UnityEngine;
using System.Collections;
namespace OgreGame
{
    public class Checkpoint : MonoBehaviour
    {


        [SerializeField]
        public float maxDistanceAway;
        private bool activated;

        Transform playerTransform;

        [SerializeField]
        CanvasGroup canvasGroup1;

        Vector3 lastCheckpointPosition;

        [SerializeField]
        PlayerStats playerStats;
        [SerializeField]
        HealPlayer healPlayer;

        bool pressedE;

        [SerializeField]
        public FogGate fogGate;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            playerTransform = PlayerTracker.instance.player.transform;
            activated = false;
            lastCheckpointPosition = playerTransform.position;
        }

        // Update is called once per frame
        void Update()
        {
            float distance = Vector3.Distance(playerTransform.position, transform.position);
            if (distance <= maxDistanceAway && !activated)
            {
                canvasGroup1.alpha = 1;
                pressedE = Input.GetKey(KeyCode.E);
                if (pressedE)
                {
                    activated = true;
                    SetLastCheckpoint(playerTransform.position);
                    playerStats.animatorHandler.PlayTargetAnimation("Sit", true);
                    playerStats.animatorHandler.StopRotation();
                    StartCoroutine(GetUp());

                }
            }
            else
            {
                canvasGroup1.alpha = 0;
            }
            if (distance > maxDistanceAway)
            {
                activated = false;
            }
        }

        public void SetLastCheckpoint(Vector3 pos)
        {
            lastCheckpointPosition = pos;
            playerStats.Heal(playerStats.maxHealth);
            healPlayer.count = 5;
            healPlayer.countText.text = healPlayer.count.ToString();
        }

        public void ReturnToCheckpoint()
        {
            playerTransform.position = lastCheckpointPosition;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, maxDistanceAway);
        }

        IEnumerator GetUp()
        {
            yield return new WaitForSeconds(3.0f);
            playerStats.animatorHandler.PlayTargetAnimation("Movement", false);
            playerStats.animatorHandler.CanRotate();
            StopAllCoroutines();
        }
    }
}
