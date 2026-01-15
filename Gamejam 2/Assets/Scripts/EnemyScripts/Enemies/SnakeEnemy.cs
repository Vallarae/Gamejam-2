using EnemyScripts.EnemyBaseScripts;
using Player.Controller;
using Powers.TornadoPower;
using UnityEngine;

namespace EnemyScripts.Enemies {
    public class SnakeEnemy : Enemy {
        private void Start() {
            Initialize();
            SetPower(GetComponent<TornadoPowerScript>());
        }
        
        private void OnDestroy() {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            PlayerPower playerPower = player.GetComponent<PlayerPower>();
            
            playerPower.AddPower(power);
        }
    }
}