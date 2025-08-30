using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{

    [SerializeField] private Weapon initialWeapon;
    [SerializeField] private Transform[] attackPositions;  
    private PlayerActions actions;
    private PlayerAnimations animations;
    private EnemyBrain enemyTarget;
    private Coroutine attackCoroutine;
    private PlayerMovement playerMovement;
    private PlayerMana PlayerMana;

    private Transform currentAttackPosition;
    private float currentAttackRotation;
    private void Awake()
    {
        actions = new PlayerActions();      // Initialize Input Action
        animations = GetComponent<PlayerAnimations>();
        playerMovement = GetComponent<PlayerMovement>();
        PlayerMana = GetComponent<PlayerMana>();
    }

    private void Start()
    {
        actions.Attack.ClickAttack.performed += ctx => Attack();
    }

    private void Update()
    {
        GetFirePosition();  
    }

    private void Attack()
    {
        if (enemyTarget == null) return;
        if(attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
        }
        attackCoroutine = StartCoroutine(IEAttack());
    }

    private IEnumerator IEAttack()
    {
        if (currentAttackPosition != null)
        {
            if(PlayerMana.CurrentMana < initialWeapon.requiredMana)
            {
                Debug.Log("Not enough mana to attack!");
                yield break; // Exit if not enough mana
            }
            Quaternion projectileRotation = Quaternion.Euler(0f, 0f, currentAttackRotation);
            Projectile projectile = Instantiate(initialWeapon.projectilePrefab, currentAttackPosition.position, projectileRotation);
            projectile.Direction = Vector3.up;
            projectile.Damage = initialWeapon.damage;
            PlayerMana.UpdateMana(initialWeapon.requiredMana);


        }
        animations.SetAttacking(true);
        yield return new WaitForSeconds(0.5f); // Assuming the attack animation takes 0.5 seconds
        animations.SetAttacking(false);
    }

    private void GetFirePosition()
    {
        Vector2 moveDirection = playerMovement.MoveDirection;
        switch (moveDirection.x)
        {
            case > 0f:
                currentAttackPosition = attackPositions[3]; // Right
                currentAttackRotation = -90f; // Rotate to Projectile face right
                break;
            case < 0f:
                currentAttackPosition = attackPositions[2]; // Left
                currentAttackRotation = -270f; // Rotate to Projectile face left
                break;
        }

        switch (moveDirection.y)
        {
            case > 0f:
                currentAttackPosition = attackPositions[0]; // Up
                currentAttackRotation = 0f; // Rotate to Projectile face up
                break;
            case < 0f:
                currentAttackPosition = attackPositions[1]; // Down
                currentAttackRotation = -180f; // Rotate to Projectile face down
                break;
        }
    }

    private void OnEnable()
    {
        actions.Enable();
        SelectionManager.OnEnemySelectedEvent += EnemySelectedCallback;
        SelectionManager.OnNoSelectionEvent += NoSelectionCallback;
        EnemyHealth.OnEnemyDeadEvent += OnEnemyDeadCallback;

    }

    private void OnEnemyDeadCallback()
    {
        enemyTarget = null; // Reset enemy target when an enemy dies
    }

    private void NoSelectionCallback()
    {
        enemyTarget = null; 
    }

    private void EnemySelectedCallback(EnemyBrain enemySelected)
    {
        enemyTarget = enemySelected;
    }

    private void OnDisable()
    {
        actions.Disable();
        SelectionManager.OnEnemySelectedEvent -= EnemySelectedCallback;
        SelectionManager.OnNoSelectionEvent -= NoSelectionCallback;
        EnemyHealth.OnEnemyDeadEvent -= OnEnemyDeadCallback;
    }
}
