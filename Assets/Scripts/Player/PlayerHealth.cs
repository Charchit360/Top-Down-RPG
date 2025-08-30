using UnityEngine;

public class PlayerHealth : MonoBehaviour,IDamgaeble
{
    [Header("Config")]
    [SerializeField] private PlayerStats stats;
    private PlayerAnimations animations;
    public void TakeDamage(float amount)
    {
        if (stats.health <= 0) return;
        stats.health -= amount;
        // Show damage text
        DamageManager.Instance.ShowDamageText(amount, transform);
        if (stats.health <= 1)
        {
            stats.health = 0;
            PlayerDead();   
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        animations = GetComponent<PlayerAnimations>();
    }

    // Update is called once per frame
    void Update()
    {
        if (stats.health <= 0)
        {
            PlayerDead();
        }
    }

    void PlayerDead()
    {
        animations.SetIsDeadAnimation();
    }
}
