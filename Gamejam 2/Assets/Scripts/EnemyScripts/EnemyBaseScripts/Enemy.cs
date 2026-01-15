using Interfaces;
using UnityEngine;
using UnityEngine.AI;

//V was here :D

/*
 * The original idea was to have some enemies have some custom logic, hence why I make this a abstract class.
 * However, I realized we dont need that and can just give every enemy the same logic (well maybe except one)
 * so ye that is why this script is so weird
 * - V (14/01/2026)
 *
 * Okay so I was wrong, we kinda need it to be like this icl ;-;
 * - V (15/01/2026)
 */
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

        public IPower power;
        
        [Space] 
        
        public float attackCooldownDuration = 3f;
        public float detectionRange;
        
        private NavMeshAgent _agent;
        private GameObject _player;
        private PlayerHealth _playerHealth;
        private int _currentHealth;

        private float _attackCooldown;

        private float _cooldownTime;

        public GameObject healDrop;

        private void OnDrawGizmos() {
            Gizmos.color = Color.red;
            
            Gizmos.DrawWireSphere(transform.position, hitRange);
            
            Gizmos.color = Color.yellow;
            
            Gizmos.DrawWireSphere(transform.position, detectionRange);
        }
        
        private void Awake() {
            int increaseBy = increasePerLevel * (level -1);
            
            health += increaseBy;
            damage += increaseBy;
            walkSpeed += increaseBy;

            _currentHealth = health;
        }
        
        private void Start() {
            Initialize();
        }

        protected void Initialize() {
            _agent = GetComponent<NavMeshAgent>();
            _player = GameObject.FindWithTag("Player");
            _playerHealth = _player.GetComponent<PlayerHealth>();
            power = GetComponent<IPower>();
            
            _agent.speed = walkSpeed;
            
            InvokeRepeating(nameof(UpdatePathfinding), 0.2f, 0.2f);
        }

        private void Update() {
            _attackCooldown -= Time.deltaTime;
            _cooldownTime += Time.deltaTime;
        }
        
        private void FixedUpdate() {
            if (_currentHealth <= 0) {
                TimerCountdown.Instance.IncreaseTime(timeIncrease);
                int chance = Random.Range(1, 100); 
                EXPBar expBar = _player.GetComponent<EXPBar>();
                
                expBar.AddXP(enemyXp);
                
                if (chance > 90 ) {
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
                range < detectionRange ? 
                    _player.transform.position : 
                    transform.position
            );

            if (ReferenceEquals(power, null)) return;

            if (_cooldownTime > power.cooldown() && range < detectionRange) {
                UseAbility();
            }
        }

        private void UseAbility() {
            power.OnUse(gameObject);
            _cooldownTime = 0f;
        }

        public void UpdateStats() {
            int increaseBy = increasePerLevel * (level -1);
            
            health += increaseBy;
            damage += increaseBy;
            walkSpeed += increaseBy;

            _currentHealth = health;
        }
        
        public void Damage(int amount) {
            _currentHealth -= amount;
        }

        protected void SetPower(IPower power) {
            this.power = power;
        }
    }
}
