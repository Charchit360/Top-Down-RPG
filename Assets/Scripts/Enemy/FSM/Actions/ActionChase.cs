using Unity.VisualScripting;
using UnityEngine;

public class ActionChase : FSMAction
{
    [SerializeField] private float chaseSpeed;
    private EnemyBrain enemy;
    private void Awake()
    {
        enemy = GetComponent<EnemyBrain>();
    }
    public override void Act()
    {
        ChasePlayer();
    }

    private void ChasePlayer()
    {
        if (enemy.player == null) return;

        if (Vector3.Distance(transform.position, enemy.player.position) >= 1.5f)
        {
            transform.position = Vector3.MoveTowards(transform.position, enemy.player.position, chaseSpeed * Time.deltaTime);
        }

        //Vector3 chaseDirection = (enemy.player.position - transform.position);
        //if (chaseDirection.magnitude >= 1.5f)
        //{
        //    transform.Translate(chaseDirection.normalized * chaseSpeed * Time.deltaTime);
        //}
    }

}
