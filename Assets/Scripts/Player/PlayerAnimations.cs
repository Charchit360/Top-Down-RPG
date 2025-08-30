using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Animator animator;

    private readonly int moveX = Animator.StringToHash("MoveX");
    private readonly int moveY = Animator.StringToHash("MoveY");
    private readonly int moving = Animator.StringToHash("Moving");
    private readonly int dead = Animator.StringToHash("Dead");
    private readonly int revive = Animator.StringToHash("Revive");
    private readonly int attacking = Animator.StringToHash("Attacking");


    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetBoolIsMovingAnimation(bool isMoving)
    {
        animator.SetBool(moving, isMoving);     // transition between idle and moving
    }

    public void SetMovingDirectionAnimation(Vector2 direction)
    {
        animator.SetFloat(moveX,direction.x);       // set move direction and transition animations accordingly
        animator.SetFloat(moveY,direction.y);   
    }

    public void SetIsDeadAnimation()
    {
        animator.SetTrigger(dead);              // Trigger dead transition to dead animation
    }

    public void ResetPlayerAnimation()
    {
        animator.SetTrigger(revive);
        SetMovingDirectionAnimation(Vector2.down);        // Revive and set animation to idle looking down
    }
    public void SetAttacking(bool value)
    {
        animator.SetBool(attacking,value);          // Trigger attack animation
    }

}
