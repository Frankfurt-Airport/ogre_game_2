// Written by Henry Schmidt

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
            // upon starting the game, gets the initial player transform, deactivates the bonfire, and sets the checkpoint position to the start of the map
            playerTransform = PlayerTracker.instance.player.transform;
            activated = false;
            lastCheckpointPosition = playerTransform.position;
        }

        // Update is called once per frame
        void Update()
        {
            // checks to see if the distance from the player to the bonfire is below a specified threshold and that the bonfire has not been activated
            float distance = Vector3.Distance(playerTransform.position, transform.position);
            if (distance <= maxDistanceAway && !activated)
            {
                // presents the "e to interact" ui
                canvasGroup1.alpha = 1;
                pressedE = Input.GetKey(KeyCode.E);
                if (pressedE)
                {
                    // if the player is in range and they've pressed e, run bonfire methods and play a sit animation
                    activated = true;
                    SetLastCheckpoint(playerTransform.position);
                    playerStats.animatorHandler.PlayTargetAnimation("Sit", true);
                    playerStats.animatorHandler.StopRotation();
                    StartCoroutine(GetUp());

                }
            }
            else
            {
                // hide ui if not in range
                canvasGroup1.alpha = 0;
            }


            if (distance > maxDistanceAway)
            {
                // disables the bonfire so that players can interact with it again after leaving the activation range
                activated = false;
            }
        }

        public void SetLastCheckpoint(Vector3 pos)
        {
            // restores player health and potion count, sets last checkpoint to the specified bonfire
            lastCheckpointPosition = pos;
            playerStats.Heal(playerStats.maxHealth);
            healPlayer.count = 5;
            healPlayer.countText.text = healPlayer.count.ToString();
        }

        public void ReturnToCheckpoint()
        {
            // called when the player dies
            // brings them back to the last bonfire
            playerTransform.position = lastCheckpointPosition;
        }

        
        void OnDrawGizmosSelected()
        {
            // for editing. draws a red wire sphere with radius maxDistanceAway from the bonfire
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, maxDistanceAway);
        }

        IEnumerator GetUp()
        {
            // player sits for 3 seconds, then gets up
            yield return new WaitForSeconds(3.0f);
            playerStats.animatorHandler.PlayTargetAnimation("Movement", false);
            playerStats.animatorHandler.CanRotate();
            StopAllCoroutines();
        }
    }
}
