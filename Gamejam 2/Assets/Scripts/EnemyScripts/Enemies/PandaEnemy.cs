using EnemyScripts.EnemyBaseScripts;
using Player.Controller;
using Powers.BambooSpikePower;
using UnityEngine;

namespace EnemyScripts.Enemies {
    public class PandaEnemy : Enemy {
        private void Start() {
            Initialize();
            SetPower(GetComponent<BambooSpikePowerScript>());
        }

        private void OnDestroy() {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            PlayerPower playerPower = player.GetComponent<PlayerPower>();
            
            playerPower.AddPower(power);
        }
    }
}