using TMPro;
using UnityEngine;

public class DamageManager : MonoBehaviour
{
    public static DamageManager Instance;
    private void Awake()
    {
        Instance = this;
    }
    [SerializeField] private DamageText damageTextPrefab;

    public void ShowDamageText(float damageAmount,Transform parent)
    {
        DamageText text = Instantiate(damageTextPrefab, parent);
        text.transform.position += Vector3.right * 0.5f; 
        text.SetDamageText(damageAmount);
    }
}
