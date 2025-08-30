using System.Runtime.CompilerServices;
using UnityEngine;

public class ActionWander : FSMAction
{
    [Header("Congfig")]
    [SerializeField] private float speed;
    [SerializeField] private float wanderTime; // if its set to 2s then enemy will move to a new location every 2 seconds
    [SerializeField] private Vector2 moveRange;

    private float timer;
    private Vector3 movePosition;
    private void Start()
    {
        GetNewDestination();
    }
    public override void Act()
    {
      timer -= Time.deltaTime;
      Vector3 moveDirection = (movePosition - transform.position).normalized;
      Vector3 movement = moveDirection * speed * Time.deltaTime;    
      if(Vector3.Distance(transform.position, movePosition) >= 0.5f)
        {
            transform.Translate(movement);
        }

        if (timer <= 0f)
        {
            GetNewDestination();
            timer = wanderTime;
        }
    }

    private void GetNewDestination()
    {
        float randomX = Random.Range(-moveRange.x, moveRange.x);
        float randomY = Random.Range(-moveRange.y, moveRange.y);
        movePosition = transform.position + new Vector3(randomX, randomY, 0f);
    }

    private void OnDrawGizmosSelected()
    {
        if(moveRange != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(transform.position, moveRange*2f);
            Gizmos.DrawLine(transform.position, movePosition);
        }
    }
}
