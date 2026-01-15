using Interfaces;
using UnityEngine;

//V was here :D
namespace Powers.TornadoPower {
    [RequireComponent(typeof(Rigidbody))]
    public class TornadoObjectScript : MonoBehaviour {
        public float speed = 5f;
        public int damage = 15;

        public GameObject owner;

        private Rigidbody _rb;
        
        private void Start() {
            _rb = GetComponent<Rigidbody>();
            _rb.useGravity = false;
            Invoke(nameof(DestroySelf), 15f);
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

            Destroy(gameObject);
        }
        
        private void DestroySelf() {
            Destroy(gameObject);
        }
        
        public void InitialiseOwner(GameObject ownerPlayer) {
            this.owner = ownerPlayer;
        }
    }
}
