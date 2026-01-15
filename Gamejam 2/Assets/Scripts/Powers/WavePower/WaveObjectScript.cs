using Interfaces;
using UnityEngine;

//V was here :D
namespace Powers.WavePower {
    public class WaveObjectScript : MonoBehaviour {
        public float speed;
        public int damage;
        
        private Rigidbody _rb;

        public GameObject owner;
        
        private void Start() {
            _rb = GetComponent<Rigidbody>();
            Invoke(nameof(DestroySelf), 5);
        }

        private void Update() {
            _rb.linearVelocity = transform.forward * speed;
        }
        
        private void OnTriggerEnter(Collider other) {
            GameObject otherObject = other.gameObject;
            
            IDamageable damageable = otherObject.GetComponent<IDamageable>();

            if (ReferenceEquals(damageable, null)) return;
            if (ReferenceEquals(otherObject, owner)) return;
            
            damageable.Damage(damage);
            
            if (other.CompareTag("Player")) { Destroy(gameObject); }
        }

        private void DestroySelf() {
            Destroy(gameObject);
        }
        
        public void InitialiseOwner(GameObject owner) {
            this.owner = owner;
            
            transform.rotation = owner.transform.rotation;
        }
    }
}
