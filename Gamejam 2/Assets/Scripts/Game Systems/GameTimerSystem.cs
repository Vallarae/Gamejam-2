using System.Collections.Generic;
using EnemyScripts.EnemyBaseScripts;
using UnityEngine;

namespace Game_Systems {
    public class GameTimerSystem : MonoBehaviour {
        public static GameTimerSystem Instance;
        
        public List<GameObject> enemies = new List<GameObject>();
        public List<Transform> spawnPositions = new List<Transform>();
        public Vector3 spawnOffset;

        private double _gameTime;
        private int _currentEnemyLevel;
        
        private void Awake() {
            if (ReferenceEquals(Instance, null)) {
                Instance = this;
            }
            else {
                Destroy(gameObject);
            }
        }

        private void Start() {
            InvokeRepeating(nameof(SpawnLogic), 1, 1);
        }

        private void SpawnLogic() {
            if (Random.Range(0, 20) > 15) {
                int spawnAmount = Random.Range(1, 15);

                for (int i = 0; i < spawnAmount; i++) {
                    SpawnEnemy();
                }
            }
        }

        private void Update() {
            _gameTime += Time.deltaTime;

            _currentEnemyLevel = 1 + (int) (_gameTime / 100); //increases the level every 100 seconds
        }

        private void SpawnEnemy() {
            GameObject enemy = GetEnemy();
            Transform position = GetSpawnPosition();
            
            Enemy enemyScript = Instantiate(enemy, position.position, Quaternion.identity).GetComponent<Enemy>();

            enemyScript.level = _currentEnemyLevel;
        }

        private GameObject GetEnemy() {
            return enemies[Random.Range(0, spawnPositions.Count - 1)];
        }

        private Transform GetSpawnPosition() {
            return spawnPositions[Random.Range(0, spawnPositions.Count - 1)] ;
        }
    }
}