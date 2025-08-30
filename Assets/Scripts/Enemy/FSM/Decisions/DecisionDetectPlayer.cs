using UnityEngine;

public class DecisionDetectPlayer : FSMDecision
{
    [SerializeField] private float range;
    [SerializeField] private LayerMask playerLayer;
    private EnemyBrain enemy;

    private void Awake()
    {
        enemy = GetComponent<EnemyBrain>();
     
    }

    public override bool Decide()
    {
        return DetectPlayer();
    }
     
    private bool DetectPlayer()
    {
        Collider2D playerCollidor = Physics2D.OverlapCircle(transform.position, range, playerLayer);
        if (playerCollidor!=null)
        {
            enemy.player = playerCollidor.transform;   
            return true;
        }
        enemy.player = null;
        return false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }


}
