using Interfaces;
using UnityEngine;

namespace EnemyScripts.Enemies {
    public class TestEnemy : MonoBehaviour, IDamageable {
        public void Damage(int amount) {
            Destroy(gameObject);
        }
    }
}