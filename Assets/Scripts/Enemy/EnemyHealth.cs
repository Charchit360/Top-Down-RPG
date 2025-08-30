using System;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamgaeble
{
    public static event Action OnEnemyDeadEvent;
    [Header("Config")]
    [SerializeField] private float health;
    private EnemyBrain enemyBrain;
    private EnemySelector enemySelector;
    private Collider2D enemyCollider;

    public float CurrentHealth { get; private set; }

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        enemyBrain = GetComponent<EnemyBrain>();
        enemySelector = GetComponent<EnemySelector>();
        enemyCollider = GetComponent<Collider2D>();
    }
    public void TakeDamage(float amount)
    {
        CurrentHealth -= amount;
        if(CurrentHealth <=0)
        {
            animator.SetTrigger("Dead");
            enemyBrain.enabled = false; 
            enemySelector.NoSelectionCallback();
            gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
            OnEnemyDeadEvent?.Invoke();
            enemyCollider.enabled = false; // Disable the collider to prevent further interactions
        }
        else
        {
            DamageManager.Instance.ShowDamageText(amount, transform);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CurrentHealth = health; 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
