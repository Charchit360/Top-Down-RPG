using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStat", menuName = "Player Stats")]          // Create an option inside menu folder to create PlayerStat Scriptable Objects

public class PlayerStats : ScriptableObject
{
    [Header("Config")]
    public int level;

    [Header("Health")]
    public float health;
    public float maxHealth;

    [Header("Mana")]
    public float mana;
    public float maxMana;

    [Header("Exp")]
    public float currentExp;                  // Store all the experience of player
    public float nextLevelExp;                // Exp required to reach next level
    public float initialNextLevelExp;         // Exp to go from level 1 to level 2
    [Range(1f, 100f)] public float ExpMultiplier;    // Used to update next level xp for each level

    public void ResetPlayer()
    {
        health = maxHealth;
        mana = maxMana;
        level = 1;
        currentExp = 0;
        nextLevelExp = initialNextLevelExp;
    }
}
