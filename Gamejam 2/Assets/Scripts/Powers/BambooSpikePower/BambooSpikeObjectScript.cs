using System;
using Interfaces;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Powers.BambooSpikePower {
    public class BambooSpikeObjectScript : MonoBehaviour {
        public float riseSpeed;
        public int spikeDamage;
        
        private Vector3 newPosition;
        private Vector3 startPosition;
        private float elapsedTime;

        private GameObject owner;
        
        private void Start() {
            Quaternion rotation = Quaternion.Euler(
                Random.Range(-20, 20),
                Random.Range(-20, 20),
                Random.Range(-20, 20)
            );
            
            transform.rotation = rotation;
                            
            newPosition = transform.position + transform.up;
            transform.position -= transform.up * 5;
            startPosition = transform.position;
        }

        private void Update() {
            elapsedTime += Time.deltaTime;
            
            float x = Mathf.Lerp(startPosition.x, newPosition.x, elapsedTime * riseSpeed);
            float y = Mathf.Lerp(startPosition.y, newPosition.y, elapsedTime * riseSpeed);
            float z = Mathf.Lerp(startPosition.z, newPosition.z, elapsedTime * riseSpeed);
            
            transform.position = new Vector3(x, y, z);

            if (transform.position == newPosition) {
                Invoke(nameof(DestroySelf), 3f);
            }
        }

        private void OnTriggerEnter(Collider other) {
            GameObject otherObject = other.gameObject;
            
            IDamageable damageable = otherObject.GetComponent<IDamageable>();

            if (ReferenceEquals(damageable, null)) return;
            if (ReferenceEquals(otherObject, owner)) return;
            
            damageable.Damage(spikeDamage);
            Destroy(gameObject);
        }

        public void SetOwner(GameObject owner) {
            this.owner = owner;
        }

        private void DestroySelf() {
            Destroy(gameObject);
        }
    }
}