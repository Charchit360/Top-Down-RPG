using UnityEngine;

public class ActionPatrol : FSMAction
{
    [Header("Config")]
    [SerializeField] private float speed;
    private Waypoint waypoint;
    private int pointIndex;


    private void Awake()
    {
        waypoint = GetComponent<Waypoint>();

    }

    public override void Act()
    {
        FollowPath();
    }
    private void FollowPath()
    {
        transform.position = Vector3.MoveTowards(transform.position, GetCurrentPosition(), speed * Time.deltaTime);
        if(Vector3.Distance(transform.position, GetCurrentPosition()) < 0.1f)
        {
            pointIndex++;
            if (pointIndex >= waypoint.Points.Length)
            {
                pointIndex = 0; // Loop back to the first point
            }
        }
    }

    private Vector3 GetCurrentPosition()
    {
        return waypoint.GetPosition(pointIndex);
    }
    
    
}
