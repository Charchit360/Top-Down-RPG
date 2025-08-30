using UnityEngine;

public class DecisionAttackPlayer : FSMDecision
{
    [SerializeField] private float attackRange;
    [SerializeField] private LayerMask playerLayer;
    private EnemyBrain enemy;
    private void Awake()
    {
        enemy = GetComponent<EnemyBrain>();
    }
    public override bool Decide()
    {
        return DecideAttack();
    }

    private bool DecideAttack()
    {
        Collider2D playerCollider = Physics2D.OverlapCircle(transform.position, attackRange, playerLayer);
        if (playerCollider != null)
        {
  
            return true;
        }
    
        return false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.black;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
