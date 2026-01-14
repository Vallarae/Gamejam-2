using Interfaces;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.VFX;

namespace EnemyScripts.EnemyBaseScripts {
    [RequireComponent(typeof(NavMeshAgent))]
    public abstract class Enemy : MonoBehaviour, IDamageable {
        public int level;
        public string name;
        public int health;
        public float hitRange;
        public int damage;
        public float walkSpeed;
        public float timeIncrease;
        public int enemyXp;
        
        [Space]
        
        public int increasePerLevel;

        [Space] 
        
        public float attackCooldownDuration = 3f;
        public float detectionRange;
        
        private NavMeshAgent _agent;
        private GameObject _player;
        private PlayerHealth _playerHealth;
        private int _currentHealth;

        private float _attackCooldown;


        public GameObject healDrop;

        private void OnDrawGizmos() {
            Gizmos.color = Color.red;
            
            Gizmos.DrawWireSphere(transform.position, hitRange);
        }
        
        private void Awake() {
            int increaseBy = increasePerLevel * (level -1);
            
            health += increaseBy;
            damage += increaseBy;
            walkSpeed += increaseBy;

            _currentHealth = health;
        }
        
        private void Start() {
            _agent = GetComponent<NavMeshAgent>();
            _player = GameObject.FindWithTag("Player");
            _playerHealth = _player.GetComponent<PlayerHealth>();
            
            _agent.speed = walkSpeed;
            
            InvokeRepeating(nameof(UpdatePathfinding), 0.2f, 0.2f);
        }

        private void Update() {
            _attackCooldown -= Time.deltaTime;
        }
        
        private void FixedUpdate() {
            if (_currentHealth <= 0) {
                TimerCountdown.Instance.IncreaseTime(timeIncrease);
                int chance = Random.Range(1, 100); 
                EXPBar expBar = _player.GetComponent<EXPBar>();
                
                expBar.AddXP(enemyXp);
                
                if (chance > 50 ) {
                    Instantiate(healDrop, transform.position, Quaternion.identity);
                }
                Destroy(gameObject);
            }
        }
        
        private void UpdatePathfinding() {
            float range = Vector3.Distance(transform.position, _player.transform.position);

            if (range <= hitRange && _attackCooldown <= 0) {
                _playerHealth.Damage(damage);
                _attackCooldown = attackCooldownDuration;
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
