

/*namespace AlligatorBossAI
{
    public class AlligatorMovement : MonoBehaviour
    {
        EnemyManager enemyManager;
        LayerMask detectionLayer;
        private void Awake()
        {
            enemyManager = GetComponent<EnemyManager>();
        }
        public void Detection()
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, enemyManager.detectionRadius, detectionLayer);
            for(int i = 0; i < colliders.Length; i++)
            {
                
            }
        }
    }
    public class EnemyManager : CharacterManager
    {
        [Header("A.I. Settings")]
        // this is the radius of the circle that surronds the enemy
        public float detectionRadius;
        bool isDoingSomething;
        // awake method
        private void Awake()
        {
        // update method
        }
        private void Update()
        {
            
        }
        private void HandleCurrentAction()
        {
            
        }
    }
}
*/