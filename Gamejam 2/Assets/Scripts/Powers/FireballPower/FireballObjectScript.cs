using Interfaces;
using UnityEngine;

//V was here :D
namespace Powers.FireballPower {
    [RequireComponent(typeof(Rigidbody))]
    public class FireballObjectScript : MonoBehaviour {
        public float flySpeed;
        public int fireBallDamage;
        
        private Rigidbody _rb;

        public GameObject owner;
        
        private void Start() {
            _rb = GetComponent<Rigidbody>();
            Invoke(nameof(DestroySelf), 5);
        }

        private void Update() {
            _rb.linearVelocity = transform.forward * flySpeed;
        }
        
        private void OnTriggerEnter(Collider other) {
            GameObject otherObject = other.gameObject;
            
            IDamageable damageable = otherObject.GetComponent<IDamageable>();

            if (ReferenceEquals(damageable, null)) return;
            if (ReferenceEquals(otherObject, owner)) return;
            
            damageable.Damage(fireBallDamage);
            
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