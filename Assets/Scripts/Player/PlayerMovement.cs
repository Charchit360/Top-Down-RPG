using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private float speed;
    private Vector2 moveDirection;
    private Rigidbody2D rb2D;

    public Vector2 MoveDirection => moveDirection; // Property to access moveDirection from other scripts

    private PlayerActions action;         // Input actions, basically a map which binds action with keys
    private PlayerAnimations animations;  // Helps transition between all the animations under blend tree
    private Player player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        action = new PlayerActions();
        rb2D = GetComponent<Rigidbody2D>();
        animations = GetComponent<PlayerAnimations>();  
        player = GetComponent<Player>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ReadMovement(); 
    }
    private void FixedUpdate()
    {
        Move();
    }
    private void Move()
    {
        if (player.Stats.health <= 0) return;
        rb2D.MovePosition(rb2D.position+(moveDirection*speed*Time.fixedDeltaTime));
    }
    private void ReadMovement()
    {
        moveDirection = action.Movement.Move.ReadValue<Vector2>().normalized;                // Read the moveDirection value according to mappings made in the PlayerActions Map
        if (moveDirection == Vector2.zero)
        {
            animations.SetBoolIsMovingAnimation(false);              // if move direrction is 0 then transition to idle animation
            return;
        }
        animations.SetBoolIsMovingAnimation(true);                 // if move direction is not 0 then transition to moving animation

        animations.SetMovingDirectionAnimation(moveDirection);                  // Set the value of parameters inside blend tree to transition between animations
    }

  
    
    private void OnEnable()
    {
        action.Enable();                    // Enable Input Action
    }
    private void OnDisable()
    {
        action.Disable();                   //Disable Input Action
    }
}
