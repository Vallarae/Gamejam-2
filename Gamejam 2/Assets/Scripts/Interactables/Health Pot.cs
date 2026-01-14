using UnityEngine;

public class HealthPot : MonoBehaviour
{

    public float deathTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke(nameof(DestroySelf), 10);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void DestroySelf(){
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerHealth health = other.gameObject.GetComponent<PlayerHealth>();
            health.Heal(5);
            Destroy(gameObject);
          
        }
    }
    
}
