using EnemyScripts.EnemyBaseScripts;
using Powers.BambooSpikePower;

namespace EnemyScripts.Enemies {
    public class PandaEnemy : Enemy {
        private void Start() {
            Initialize();
            SetPower(GetComponent<BambooSpikePowerScript>());
        }
    }
}