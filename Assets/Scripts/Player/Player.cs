using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private PlayerStats stats;
    private PlayerAnimations animations;
    public PlayerMana playerMana { get; private set; }

    public PlayerStats Stats=> stats;

    private void Awake()
    {
        animations = GetComponent<PlayerAnimations>();
        playerMana = GetComponent<PlayerMana>();
    }
    public void ResetPlayer()
    {
        stats.ResetPlayer();

        // Reset Animation
        animations.ResetPlayerAnimation();
        playerMana.ResetMana(); // Reset Mana to maxMana
    }

   
}
