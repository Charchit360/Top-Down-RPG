using UnityEditorInternal;
using UnityEngine;

public class PlayerExp : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private PlayerStats stats;

    public void AddExp(float amount)
    {
        stats.currentExp += amount;
        while(stats.currentExp >= stats.nextLevelExp)
        {
            stats.currentExp -= stats.nextLevelExp;
            NextLevel();
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            AddExp(300f);
        }
    }
    public void NextLevel()
    {
        stats.level++;
        float currentExpRequired = stats.nextLevelExp;
        float newNextLevelExp = Mathf.Round(currentExpRequired + (stats.nextLevelExp * (stats.ExpMultiplier / 100)));
        stats.nextLevelExp = newNextLevelExp;
        
    }
}
