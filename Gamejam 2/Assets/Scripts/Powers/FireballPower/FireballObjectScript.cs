using System.Runtime.InteropServices;
using UnityEngine;

//V was here :D
namespace Powers.FireballPower {
    [RequireComponent(typeof(Rigidbody))]
    public class FireballObjectScript : MonoBehaviour {
        public float flySpeed;

        private Rigidbody _rb;

        public GameObject owner;
        
        private void Start() {
            _rb = GetComponent<Rigidbody>();
            Invoke(nameof(DestroySelf), 5);
        }

        private void Update() {
            _rb.linearVelocity = transform.forward * flySpeed;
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