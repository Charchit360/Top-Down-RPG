using Unity.VisualScripting;
using UnityEngine;

public enum WeaponType
{
   Magic,Melee
}
[CreateAssetMenu(fileName = "Weapon")]
public class Weapon : ScriptableObject
{
    [Header("Config")]
    public Sprite icon;
    public WeaponType weaponType;
    public float damage;

    [Header("Projectile")]
    public Projectile projectilePrefab;
    public float requiredMana;
    
}
