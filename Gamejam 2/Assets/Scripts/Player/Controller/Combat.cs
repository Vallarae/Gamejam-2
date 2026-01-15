using Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

//V was here :D
namespace Player.Controller {
    public class Combat : MonoBehaviour {
        public int damage = 3;
        
        [Space]
        
        public float range;
        public float hitboxSize;
        public float attackCooldownDuration;
        
        private bool _attackInputDown;
        private float _attackCooldown;

        #region Unity Functions

        private void OnDrawGizmos() {
            Gizmos.color = _attackCooldown < 0 ? Color.red : Color.green;

            //Gizmos.DrawWireCube(transform.position + transform.forward * range, GetHitbox());
            Gizmos.DrawWireSphere(transform.position + transform.forward * range, hitboxSize);
        }

        private void Update() {
            _attackCooldown -= Time.deltaTime;
        }
        
        private void FixedUpdate() {
            Attack();
        }

        #endregion

        #region Input Methods

        public void OnAttack(InputAction.CallbackContext cc) {
            _attackInputDown = cc.performed;
        }

        #endregion

        #region AttackFunctions

        private void Attack() {
            if (!_attackInputDown || _attackCooldown > 0) return;
            
            Collider[] colliders = Physics.OverlapSphere(transform.position + transform.forward * range, hitboxSize);

            foreach (Collider c in colliders) {
                IDamageable damageable = c.GetComponent<IDamageable>();
                if (ReferenceEquals(damageable, null)) continue;
                if (c.gameObject.CompareTag("Player")) continue;
                
                damageable.Damage(damage);
            }

            _attackCooldown = attackCooldownDuration;
        }

        #endregion
    }
}