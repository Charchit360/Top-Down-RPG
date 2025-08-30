using Unity.VisualScripting;
using UnityEngine;

public class PlayerMana : MonoBehaviour
{
    [SerializeField] private PlayerStats stats;
    public float CurrentMana { get; private set; }


    private void Start()
    {
       ResetMana(); 
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            UpdateMana(1.0f);
        }
    }
    public void UpdateMana(float amount)
    {
        if(stats.mana >= amount) stats.mana = Mathf.Max(stats.mana-=amount,0f);
        CurrentMana = stats.mana;   
    }
    public void ResetMana()
    {
        CurrentMana = stats.maxMana; // Reset CurrentMana to maxMana
    }

}
