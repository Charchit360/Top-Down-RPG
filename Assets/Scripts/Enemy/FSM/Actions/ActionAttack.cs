using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class ActionAttack : FSMAction
{
    [SerializeField] private float damage;
    [SerializeField] private float timeBwattacks;
    private EnemyBrain enemy;
   
    private float timer;
    private void Awake()
    {
        enemy = GetComponent<EnemyBrain>();
    }
    public override void Act()
    {
       AttackPlayer();
    }

    private void AttackPlayer()
    {
        if(enemy.player == null)
        {
            return;
        }
        timer-=Time.deltaTime;

        if(timer <= 0)
        {
            IDamgaeble player = enemy.player.GetComponent<IDamgaeble>();  // return the first component which implements IDamageable
            if (player != null)
            {
                player.TakeDamage(damage);
                timer = timeBwattacks;
            }
        }
    }

    
}
