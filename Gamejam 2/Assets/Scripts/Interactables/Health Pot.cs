using UnityEngine;

public class HealthPot : MonoBehaviour
{
    public float deathTime;
    
    void Start()
    {
        Invoke(nameof(DestroySelf), 10);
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
