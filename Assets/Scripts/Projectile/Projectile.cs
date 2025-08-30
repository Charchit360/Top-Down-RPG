using Unity.Cinemachine;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed;

    public Vector3 Direction { get; set; }
    public float Damage { get; set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
     transform.Translate(Direction*(speed*Time.deltaTime));    
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        collision.GetComponent<IDamgaeble>()?.TakeDamage(Damage);
        Destroy(gameObject);
       
    }
}
