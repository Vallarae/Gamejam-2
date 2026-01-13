using Interfaces;
using UnityEngine;
using UnityEngine.AI;

namespace EnemyScripts.EnemyBaseScripts {
    [RequireComponent(typeof(NavMeshAgent))]
    public abstract class Enemy : MonoBehaviour, IDamageable {
        public int level;
        public string name;
        public int health;
        public float hitRange;
        public int damage;
        public float walkSpeed;
        public float detectionRange;
        
        [Space]
        
        public int increasePerLevel; 
        
        private NavMeshAgent _agent;
        private GameObject _player;
        private int _currentHealth;
        
        private void Awake() {
            int increaseBy = increasePerLevel * (level -1);
            
            health += increaseBy;
            damage += increaseBy;
            walkSpeed += increaseBy;
            hitRange += increaseBy / 3f;

            _currentHealth = health;
        }
        
        private void Start() {
            _agent = GetComponent<NavMeshAgent>();
            _player = GameObject.FindWithTag("Player");
            
            _agent.speed = walkSpeed;
            
            InvokeRepeating(nameof(UpdatePathfinding), 0.2f, 0.2f);
        }
        
        private void FixedUpdate() {
            if (_currentHealth <= 0) Destroy(gameObject);
        }
        
        private void UpdatePathfinding() {
            float range = Vector3.Distance(transform.position, _player.transform.position);

            if (hitRange <= range) {
                //do the player damage thing here
            }
            
            _agent.SetDestination(
                range > detectionRange ? 
                    _player.transform.position : 
                    transform.position
            );
        }
        
        public void Damage(int amount) {
            _currentHealth -= amount;
        }
    }
}